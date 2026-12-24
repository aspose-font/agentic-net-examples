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
            // Input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/positioned.png";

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
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Positioned";
            double fontSize = 48; // points

            // Render text to a bitmap stream using RenderingUtils
            using Stream textStream = RenderingUtils.DrawText(font, text, fontSize);
            using var renderedBitmap = new System.Drawing.Bitmap(textStream);

            // Create final bitmap with enough space and draw the rendered text at (50,100)
            int finalWidth = Math.Max(renderedBitmap.Width + 100, 200);
            int finalHeight = Math.Max(renderedBitmap.Height + 150, 200);
            using var finalBitmap = new System.Drawing.Bitmap(finalWidth, finalHeight);
            using (var graphics = System.Drawing.Graphics.FromImage(finalBitmap))
            {
                graphics.Clear(System.Drawing.Color.White);
                graphics.DrawImage(renderedBitmap, 50f, 100f);
            }

            // Save the final PNG
            finalBitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary output
            Console.WriteLine($"Rendered \"{text}\" to {outputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
