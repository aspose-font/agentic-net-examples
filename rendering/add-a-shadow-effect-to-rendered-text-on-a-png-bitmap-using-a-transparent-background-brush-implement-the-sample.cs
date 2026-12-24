using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/result.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Aspose.Font.Font font = Aspose.Font.Font.Open(fd);

            // Text to render
            string text = "Hello, Aspose!";
            double fontSize = 48.0;

            // Render text to a bitmap stream using Aspose.Font RenderingUtils
            using Stream renderedStream = RenderingUtils.DrawText(font, text, fontSize);
            using Bitmap originalBitmap = new Bitmap(renderedStream);

            // Create bitmap with space for shadow
            int shadowOffset = 5;
            int width = originalBitmap.Width + shadowOffset;
            int height = originalBitmap.Height + shadowOffset;
            using Bitmap finalBitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(finalBitmap))
            {
                g.Clear(Color.Transparent);

                // Prepare a color matrix to render the shadow as semi‑transparent black
                ColorMatrix cm = new ColorMatrix(new float[][]
                {
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 0.5f, 0},
                    new float[] {0, 0, 0, 0, 1}
                });
                using ImageAttributes ia = new ImageAttributes();
                ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                // Draw shadow
                g.DrawImage(
                    originalBitmap,
                    new Rectangle(shadowOffset, shadowOffset, originalBitmap.Width, originalBitmap.Height),
                    0, 0, originalBitmap.Width, originalBitmap.Height,
                    GraphicsUnit.Pixel,
                    ia);

                // Draw original bitmap on top
                g.DrawImage(originalBitmap, 0, 0, originalBitmap.Width, originalBitmap.Height);
            }

            // Save final bitmap as PNG
            finalBitmap.Save(outputPath, ImageFormat.Png);

            // Summary output
            Console.WriteLine($"Rendered text \"{text}\" using font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
