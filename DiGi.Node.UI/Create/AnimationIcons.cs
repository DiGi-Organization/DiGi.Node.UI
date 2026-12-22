using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the frames of the tray icon while a job runs (08 §2): the icon fading out and back.
        /// </summary>
        /// <param name="icon">The icon of the application, or null.</param>
        /// <returns>The frames, empty without an icon.</returns>
        public static List<Icon> AnimationIcons(Icon? icon)
        {
            List<Icon> result = [];
            if (icon is null)
            {
                return result;
            }

            using Bitmap bitmap_Source = icon.ToBitmap();

            foreach (float opacity in new float[] { 1.0f, 0.75f, 0.5f, 0.75f })
            {
                using Bitmap bitmap = new(bitmap_Source.Width, bitmap_Source.Height, PixelFormat.Format32bppArgb);
                using (Graphics graphics = Graphics.FromImage(bitmap))
                using (ImageAttributes imageAttributes = new())
                {
                    imageAttributes.SetColorMatrix(new ColorMatrix() { Matrix33 = opacity });
                    graphics.DrawImage(bitmap_Source, new Rectangle(0, 0, bitmap.Width, bitmap.Height), 0, 0, bitmap_Source.Width, bitmap_Source.Height, GraphicsUnit.Pixel, imageAttributes);
                }

                using MemoryStream memoryStream_Image = new();
                bitmap.Save(memoryStream_Image, ImageFormat.Png);

                // An .ico of one PNG image: the icon owns its data, so no icon handle has to be destroyed.
                using MemoryStream memoryStream = new();
                using (BinaryWriter binaryWriter = new(memoryStream, System.Text.Encoding.UTF8, true))
                {
                    binaryWriter.Write((short)0);
                    binaryWriter.Write((short)1);
                    binaryWriter.Write((short)1);
                    binaryWriter.Write((byte)(bitmap.Width >= 256 ? 0 : bitmap.Width));
                    binaryWriter.Write((byte)(bitmap.Height >= 256 ? 0 : bitmap.Height));
                    binaryWriter.Write((byte)0);
                    binaryWriter.Write((byte)0);
                    binaryWriter.Write((short)1);
                    binaryWriter.Write((short)32);
                    binaryWriter.Write((int)memoryStream_Image.Length);
                    binaryWriter.Write(22);
                    binaryWriter.Write(memoryStream_Image.ToArray());
                }

                memoryStream.Position = 0;
                result.Add(new Icon(memoryStream));
            }

            return result;
        }
    }
}
