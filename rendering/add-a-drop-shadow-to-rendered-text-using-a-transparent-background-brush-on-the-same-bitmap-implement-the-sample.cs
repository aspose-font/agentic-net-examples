using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/rendered_with_shadow.png";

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
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
            );
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Render text to a bitmap stream
            using var textStream = RenderingUtils.DrawText(font, "Hello, Aspose!", 48);
            textStream.Position = 0;
            using var originalBitmap = new System.Drawing.Bitmap(textStream);

            // Create bitmap with drop shadow
            var shadowBitmap = new System.Drawing.Bitmap(
                originalBitmap.Width,
                originalBitmap.Height,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb
            );

            using (var g = System.Drawing.Graphics.FromImage(shadowBitmap))
            {
                g.Clear(System.Drawing.Color.Transparent);

                // Prepare a semi‑transparent black color matrix
                var colorMatrix = new System.Drawing.Imaging.ColorMatrix(new float[][]
                {
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 0, 0},
                    new float[] {0, 0, 0, 0.5f, 0},
                    new float[] {0, 0, 0, 0, 1}
                });
                var imgAttr = new System.Drawing.Imaging.ImageAttributes();
                imgAttr.SetColorMatrix(colorMatrix);

                // Draw shadow (offset by 5,5)
                g.DrawImage(
                    originalBitmap,
                    new System.Drawing.Rectangle(5, 5, originalBitmap.Width, originalBitmap.Height),
                    0, 0, originalBitmap.Width, originalBitmap.Height,
                    System.Drawing.GraphicsUnit.Pixel,
                    imgAttr
                );

                // Draw original text on top
                g.DrawImage(originalBitmap, 0, 0, originalBitmap.Width, originalBitmap.Height);
            }

            // Save the final PNG
            using var outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            shadowBitmap.Save(outFile, System.Drawing.Imaging.ImageFormat.Png);

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) -> {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
