using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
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
            string inputPath = "samples/Montserrat-Regular.cff";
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
            var fd = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Aspose.Font.Font font = Aspose.Font.Font.Open(fd);

            // Text to render
            string text = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. " +
                          "Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.";

            // Rendering parameters
            double fontSize = 48;               // points
            int maxWidth = 600;                 // pixels for word wrap
            var lineSpacing = default(RenderingUtils.LineSpacingType);
            int lineSpacingValue = 0;           // default line spacing

            // Render text to a bitmap stream using RenderingUtils (handles word wrap via maxWidth)
            using (Stream renderedStream = RenderingUtils.DrawText(
                font,
                text,
                fontSize,
                lineSpacing,
                lineSpacingValue,
                maxWidth))
            {
                // Load the rendered bitmap
                using (Bitmap renderedBitmap = new Bitmap(renderedStream))
                {
                    // Create a larger bitmap to apply offset (coordinateX=50, coordinateY=200)
                    int offsetX = 50;
                    int offsetY = 200;
                    int finalWidth = Math.Max(renderedBitmap.Width + offsetX, offsetX + 1);
                    int finalHeight = Math.Max(renderedBitmap.Height + offsetY, offsetY + 1);

                    using (Bitmap finalBitmap = new Bitmap(finalWidth, finalHeight))
                    {
                        using (Graphics g = Graphics.FromImage(finalBitmap))
                        {
                            g.Clear(Color.White);
                            g.DrawImage(renderedBitmap, offsetX, offsetY, renderedBitmap.Width, renderedBitmap.Height);
                        }

                        // Save the final PNG
                        finalBitmap.Save(outputPath, ImageFormat.Png);
                    }
                }
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Rendered text saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
