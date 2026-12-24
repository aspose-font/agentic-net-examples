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
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/vertical.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Open the font
            Aspose.Font.Font font = Font.Open(FontType.CFF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello World";

            // Font size (points)
            double fontSize = 48;

            // Render text to a stream (horizontal layout)
            Stream renderedStream = RenderingUtils.DrawText(font, text, fontSize);

            // Load the rendered image
            using (var bitmap = new System.Drawing.Bitmap(renderedStream))
            {
                // Rotate to achieve vertical top‑down layout
                bitmap.RotateFlip(System.Drawing.RotateFlipType.Rotate90FlipNone);

                // Save as PNG
                bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
            }

            // Summary output
            Console.WriteLine($"Rendered vertical text to '{outputPath}' using font '{font.FontName}' ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
