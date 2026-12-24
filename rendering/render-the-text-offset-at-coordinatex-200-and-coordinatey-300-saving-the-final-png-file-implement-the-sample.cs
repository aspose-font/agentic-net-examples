using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using System;
using System.IO;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/Offset.png";

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load font
            var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Render text to a stream (PNG)
            using Stream textStream = RenderingUtils.DrawText(font, "Offset", 48);
            if (textStream == null)
            {
                Console.Error.WriteLine("Rendering returned null stream.");
                Environment.ExitCode = 1;
                return;
            }

            // Load rendered image
            using var renderedImage = System.Drawing.Image.FromStream(textStream);

            // Create canvas with offset
            int offsetX = 200;
            int offsetY = 300;
            int canvasWidth = renderedImage.Width + offsetX;
            int canvasHeight = renderedImage.Height + offsetY;

            using var canvas = new System.Drawing.Bitmap(canvasWidth, canvasHeight);
            using (var g = System.Drawing.Graphics.FromImage(canvas))
            {
                g.Clear(System.Drawing.Color.Transparent);
                g.DrawImage(renderedImage, offsetX, offsetY, renderedImage.Width, renderedImage.Height);
            }

            // Save final PNG
            canvas.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
