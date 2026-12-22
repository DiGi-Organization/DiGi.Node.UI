using DiGi.Node.UI.Classes;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads benchmark.json. A missing file gives null; a file that cannot be read or that is not a JSON object is logged and gives null too, so the computer is measured again.
        /// </summary>
        /// <param name="path">The path of the file.</param>
        /// <returns>The last benchmark, or null.</returns>
        public static NodeBenchmarkState? NodeBenchmarkState(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return null;
            }

            try
            {
                if (JsonNode.Parse(File.ReadAllText(path)) is JsonObject jsonObject)
                {
                    return new NodeBenchmarkState(jsonObject);
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException or ArgumentException)
            {
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the file of the last benchmark is damaged; the computer is measured again", nameof(Classes.NodeBenchmarkState));

            return null;
        }
    }
}
