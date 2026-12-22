using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace DiGi.Node.Canary.Classes
{
    /// <summary>
    /// The frozen kernel of the benchmark (D140): is the sun hidden, for 40 points and 16 directions, by the 192 triangles of one building and its neighbors.
    /// <para>It uses only additions, multiplications and divisions of doubles, which every processor rounds the same way, so each round has one right result. Nothing here may change without a new version of the scale.</para>
    /// </summary>
    internal static class ShadingBenchmark
    {
        private const int PointCount = 40;

        private const int DirectionCount = 16;

        private const int Repetitions = 3;

        // The right result of one round.
        private const ulong Checksum = 0x1DEB1370ED7F4F38;

        // Position and size of each box in meters: the wings, the roof parts and the neighbors.
        private static readonly double[] boxes =
        [
            0, 0, 0, 24, 12, 9,
            0, 12, 0, 10, 14, 9,
            0, 0, 9, 24, 0.4, 1,
            0, 11.6, 9, 24, 0.4, 1,
            4, 3, 9, 3, 3, 2.5,
            14, 5, 9, 5, 4, 3,
            2, 18, 9, 4, 4, 2,
            10, 12, 0, 6, 3, 3.5,
            36, -4, 0, 12, 18, 15,
            36, 20, 0, 12, 10, 6,
            -22, 0, 0, 14, 20, 12,
            -20, 26, 0, 10, 10, 21,
            2, -24, 0, 20, 10, 18,
            28, -26, 0, 14, 12, 9,
            6, 34, 0, 16, 10, 27,
            28, 36, 0, 8, 8, 8,
        ];

        /// <summary>
        /// Measures the rounds per second on one thread and on several, each three times, and takes the best.
        /// </summary>
        /// <param name="threads">The number of threads.</param>
        /// <param name="duration">The length of one run.</param>
        /// <returns>The two scores.</returns>
        /// <exception cref="InvalidOperationException">A round gave a wrong result.</exception>
        internal static (int SingleThread, int MultiThread) Run(int threads, TimeSpan duration)
        {
            double[] triangles = Triangles();
            double[] points = Points();
            double[] directions = Directions();

            double single = 0;
            double multi = 0;
            for (int i = 0; i < Repetitions; i++)
            {
                single = Math.Max(single, Measure(triangles, points, directions, 1, duration));
            }

            for (int i = 0; i < Repetitions; i++)
            {
                multi = Math.Max(multi, Measure(triangles, points, directions, threads, duration));
            }

            return ((int)Math.Round(single), (int)Math.Round(multi));
        }

        // Rounds per second of all threads together. Each thread works on its own until the time is over; the last one ends the measurement.
        private static double Measure(double[] triangles, double[] points, double[] directions, int threads, TimeSpan duration)
        {
            long rounds = 0;
            ulong checksum_Wrong = Checksum;
            Stopwatch stopwatch = new();
            using Barrier barrier = new(threads, _ => stopwatch.Start());
            List<Thread> list = [];
            for (int i = 0; i < threads; i++)
            {
                Thread thread = new(() =>
                {
                    barrier.SignalAndWait();
                    long count = 0;
                    while (stopwatch.Elapsed < duration)
                    {
                        ulong checksum = Round(triangles, points, directions);
                        if (checksum != Checksum)
                        {
                            Volatile.Write(ref checksum_Wrong, checksum);
                            return;
                        }

                        count++;
                    }

                    Interlocked.Add(ref rounds, count);
                });
                list.Add(thread);
                thread.Start();
            }

            foreach (Thread thread in list)
            {
                thread.Join();
            }

            double seconds = stopwatch.Elapsed.TotalSeconds;
            if (checksum_Wrong != Checksum)
            {
                throw new InvalidOperationException(FormattableString.Invariant($"The benchmark calculated 0x{checksum_Wrong:X16} instead of 0x{Checksum:X16}."));
            }

            return rounds / seconds;
        }

        // Compiled fully at once: otherwise the first runs would measure the compiler.
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        private static ulong Round(double[] triangles, double[] points, double[] directions)
        {
            ulong result = 14695981039346656037;
            for (int i = 0; i < points.Length; i += 3)
            {
                double x = points[i];
                double y = points[i + 1];
                double z = points[i + 2];
                for (int j = 0; j < directions.Length; j += 3)
                {
                    double dx = directions[j];
                    double dy = directions[j + 1];
                    double dz = directions[j + 2];
                    int hit = triangles.Length;
                    for (int k = 0; k < triangles.Length; k += 9)
                    {
                        // Möller and Trumbore: corner, first edge, second edge.
                        double ax = triangles[k + 3];
                        double ay = triangles[k + 4];
                        double az = triangles[k + 5];
                        double bx = triangles[k + 6];
                        double by = triangles[k + 7];
                        double bz = triangles[k + 8];
                        double px = (dy * bz) - (dz * by);
                        double py = (dz * bx) - (dx * bz);
                        double pz = (dx * by) - (dy * bx);
                        double determinant = (ax * px) + (ay * py) + (az * pz);
                        if (determinant > -1e-9 && determinant < 1e-9)
                        {
                            continue;
                        }

                        double inverse = 1 / determinant;
                        double sx = x - triangles[k];
                        double sy = y - triangles[k + 1];
                        double sz = z - triangles[k + 2];
                        double u = ((sx * px) + (sy * py) + (sz * pz)) * inverse;
                        if (u < 0 || u > 1)
                        {
                            continue;
                        }

                        double qx = (sy * az) - (sz * ay);
                        double qy = (sz * ax) - (sx * az);
                        double qz = (sx * ay) - (sy * ax);
                        double v = ((dx * qx) + (dy * qy) + (dz * qz)) * inverse;
                        if (v < 0 || u + v > 1)
                        {
                            continue;
                        }

                        if (((bx * qx) + (by * qy) + (bz * qz)) * inverse > 1e-6)
                        {
                            hit = k;
                            break;
                        }
                    }

                    result = (result ^ (ulong)hit) * 1099511628211;
                }
            }

            return result;
        }

        // From half angles, so that no sine of a library is needed.
        private static double[] Directions()
        {
            double[] result = new double[DirectionCount * 3];
            for (int i = 0; i < DirectionCount; i++)
            {
                double azimuth = ((i + 0.5) / (DirectionCount / 2)) - 1;
                double elevation = 0.1 + (0.02 * i);
                double horizontal = (1 - (elevation * elevation)) / (1 + (elevation * elevation));
                result[i * 3] = horizontal * 2 * azimuth / (1 + (azimuth * azimuth));
                result[(i * 3) + 1] = -horizontal * (1 - (azimuth * azimuth)) / (1 + (azimuth * azimuth));
                result[(i * 3) + 2] = 2 * elevation / (1 + (elevation * elevation));
            }

            return result;
        }

        // On the ground, on the south side and on the roof of the building.
        private static double[] Points()
        {
            double[] result = new double[PointCount * 3];
            for (int i = 0; i < PointCount; i++)
            {
                double along = 1.3 + (i % 10 * 2.3);
                (double y, double z) = (i / 10) switch
                {
                    0 => (-3.7, 0.01),
                    1 => (-0.01, 2.1),
                    2 => (-0.01, 6.3),
                    _ => (2.2, 9.01),
                };
                result[i * 3] = along;
                result[(i * 3) + 1] = y;
                result[(i * 3) + 2] = z;
            }

            return result;
        }

        // Two triangles for each side of each box: a corner and two edges.
        private static double[] Triangles()
        {
            List<double> result = [];
            for (int i = 0; i < boxes.Length; i += 6)
            {
                for (int axis = 0; axis < 3; axis++)
                {
                    int axis_1 = (axis + 1) % 3;
                    int axis_2 = (axis + 2) % 3;
                    for (int side = 0; side < 2; side++)
                    {
                        for (int half = 0; half < 2; half++)
                        {
                            double[] triangle = new double[9];
                            for (int j = 0; j < 3; j++)
                            {
                                triangle[j] = boxes[i + j];
                            }

                            triangle[axis] += side * boxes[i + 3 + axis];
                            if (half == 1)
                            {
                                triangle[axis_1] += boxes[i + 3 + axis_1];
                                triangle[axis_2] += boxes[i + 3 + axis_2];
                            }

                            triangle[3 + axis_1] = (half == 0 ? 1 : -1) * boxes[i + 3 + axis_1];
                            triangle[6 + axis_2] = (half == 0 ? 1 : -1) * boxes[i + 3 + axis_2];
                            result.AddRange(triangle);
                        }
                    }
                }
            }

            return [.. result];
        }
    }
}
