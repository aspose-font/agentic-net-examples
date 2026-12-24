using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string fontPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/overlay.png";

            // Verify input file exists
            if (!File.Exists(fontPath))
            {
                Console.Error.WriteLine($"File not found: {fontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(fontPath)));
            Aspose.Font.Font font = Aspose.Font.Font.Open(fontDef);

            // Render text to a bitmap stream
            using Stream textStream = RenderingUtils.DrawText(font, "Overlay Text", 48);
            using Bitmap textBitmap = new Bitmap(textStream);

            // Create a base bitmap with transparent background
            int width = Math.Max(textBitmap.Width + 100, 400);
            int height = Math.Max(textBitmap.Height + 100, 200);
            using Bitmap baseBitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(baseBitmap))
            {
                g.Clear(Color.Transparent);
                // Draw the rendered text onto the base bitmap
                g.DrawImage(textBitmap, new Point(50, 50));
            }

            // Save the final PNG
            baseBitmap.Save(outputPath, ImageFormat.Png);

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Overlay text rendered and saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
