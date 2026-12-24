using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/vertical.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the font
            var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            const string text = "Stacked";
            double fontSize = 72.0; // points

            // Render horizontal bitmap using RenderingUtils
            using Stream bitmapStream = RenderingUtils.DrawText(font, text, fontSize);
            using var originalBitmap = (System.Drawing.Bitmap)System.Drawing.Image.FromStream(bitmapStream);

            // Create a new bitmap for vertical rendering (rotate 90° clockwise)
            int verticalWidth = originalBitmap.Height;
            int verticalHeight = originalBitmap.Width;
            using var verticalBitmap = new System.Drawing.Bitmap(verticalWidth, verticalHeight);
            using (var g = System.Drawing.Graphics.FromImage(verticalBitmap))
            {
                g.Clear(System.Drawing.Color.White);
                g.TranslateTransform(verticalWidth / 2f, verticalHeight / 2f);
                g.RotateTransform(90);
                g.TranslateTransform(-originalBitmap.Width / 2f, -originalBitmap.Height / 2f);
                g.DrawImageUnscaled(originalBitmap, 0, 0);
            }

            // Save the final PNG
            verticalBitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary output
            Console.WriteLine($"Rendered vertical text \"{text}\" to {outputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
