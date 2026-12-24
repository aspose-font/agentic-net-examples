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
            // Hardcoded input and output paths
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
            var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render and font size
            string text = "Hello, Aspose!";
            double fontSize = 48.0;

            // Render text to a stream (PNG)
            using (Stream renderStream = RenderingUtils.DrawText(font, text, fontSize))
            {
                // Load rendered image
                using (var originalImage = System.Drawing.Image.FromStream(renderStream))
                {
                    // Create a new bitmap with translation offset (10, 20)
                    int offsetX = 10;
                    int offsetY = 20;
                    int newWidth = originalImage.Width + offsetX;
                    int newHeight = originalImage.Height + offsetY;

                    using (var finalBitmap = new System.Drawing.Bitmap(newWidth, newHeight))
                    {
                        using (var graphics = System.Drawing.Graphics.FromImage(finalBitmap))
                        {
                            graphics.Clear(System.Drawing.Color.Transparent);
                            graphics.DrawImage(originalImage, offsetX, offsetY);
                        }

                        // Save the final PNG
                        finalBitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
                    }
                }
            }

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
