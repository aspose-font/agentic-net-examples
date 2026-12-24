using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class SimpleGlyphOutlinePainter : IGlyphOutlinePainter
{
    public void MoveTo(MoveTo moveTo) { }
    public void LineTo(LineTo lineTo) { }
    public void CurveTo(CurveTo curveTo) { }
    public void ClosePath(ClosePath closePath) { }
    public void ClosePath() { }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input TrueType font (metadata)
            string ttfPath = "samples/Montserrat-Regular.ttf";
            if (!File.Exists(ttfPath))
            {
                Console.Error.WriteLine($"File not found: {ttfPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Input font for rendering (CFF works with RenderingUtils)
            string renderPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(renderPath))
            {
                Console.Error.WriteLine($"File not found: {renderPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Output BMP image
            string outputPath = "output/rendered.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load TrueType font
            var ttfDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(ttfPath)));
            Font ttfFont = Font.Open(ttfDef);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Failed to open TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load rendering font
            var renderDef = new FontDefinition(FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(renderPath)));
            Font renderFont = Font.Open(renderDef);
            if (renderFont == null)
            {
                Console.Error.WriteLine("Failed to open rendering font.");
                Environment.ExitCode = 1;
                return;
            }

            // Render text to stream
            string text = "Hello, Aspose!";
            double fontSize = 48;
            using Stream imgStream = RenderingUtils.DrawText(renderFont, text, fontSize);

            // Convert stream to bitmap and save as BMP
            using var bitmap = (System.Drawing.Bitmap)System.Drawing.Image.FromStream(imgStream);
            bitmap.Save(outputPath, ImageFormat.Bmp);

            // Summary output
            Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) loaded from {ttfPath}");
            Console.WriteLine($"Rendered text saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
