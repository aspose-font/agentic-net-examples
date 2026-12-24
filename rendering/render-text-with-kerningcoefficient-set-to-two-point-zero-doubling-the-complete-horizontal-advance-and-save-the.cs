using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Gdi = System.Drawing;
using GdiDrawing2D = System.Drawing.Drawing2D;
using GdiImaging = System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/rendered.png";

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

            // Text to render
            string text = "Hello, World!";
            double fontSize = 48.0;

            // Render text to a PNG stream (default rendering)
            using Stream pngStream = RenderingUtils.DrawText(font, text, fontSize);
            using Gdi.Image originalImage = Gdi.Image.FromStream(pngStream);

            // Double horizontal advance by scaling width 2×
            int newWidth = originalImage.Width * 2;
            int height = originalImage.Height;
            using var stretchedBitmap = new Gdi.Bitmap(newWidth, height);
            using (Gdi.Graphics graphics = Gdi.Graphics.FromImage(stretchedBitmap))
            {
                graphics.Clear(Gdi.Color.White);
                graphics.InterpolationMode = GdiDrawing2D.InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(
                    originalImage,
                    new Gdi.Rectangle(0, 0, newWidth, height)
                );
            }

            // Save the final PNG
            stretchedBitmap.Save(outputPath, GdiImaging.ImageFormat.Png);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
