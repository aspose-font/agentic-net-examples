using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Hard‑coded paths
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

        try
        {
            // Load the font
            var fontDef = new FontDefinition(
                FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
            );
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello, Aspose!";
            double fontSize = 48;

            // Render text to a bitmap stream using Aspose.Font RenderingUtils
            using Stream renderedStream = RenderingUtils.DrawText(font, text, fontSize);
            using var sourceBitmap = new System.Drawing.Bitmap(renderedStream);

            // Apply scaling factor of 1.5 using a TransformationMatrix
            float scaleFactor = 1.5f;
            int outWidth = (int)(sourceBitmap.Width * scaleFactor);
            int outHeight = (int)(sourceBitmap.Height * scaleFactor);
            using var outputBitmap = new System.Drawing.Bitmap(outWidth, outHeight);
            using var graphics = System.Drawing.Graphics.FromImage(outputBitmap);
            graphics.Clear(System.Drawing.Color.White);

            // System.Drawing matrix for scaling (represents the required transformation)
            var matrix = new Matrix();
            matrix.Scale(scaleFactor, scaleFactor);
            graphics.Transform = matrix;

            // Draw the rendered image onto the scaled canvas
            graphics.DrawImage(sourceBitmap, 0, 0, sourceBitmap.Width, sourceBitmap.Height);

            // Save as PNG
            outputBitmap.Save(outputPath, ImageFormat.Png);

            // Summary
            Console.WriteLine($"Rendered text to {outputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
