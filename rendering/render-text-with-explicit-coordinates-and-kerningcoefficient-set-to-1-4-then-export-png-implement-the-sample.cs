using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

class GlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Drawing2D.GraphicsPath _path;
    private readonly double _offsetX;
    private readonly double _offsetY;
    private double _currentX;
    private double _currentY;

    public GlyphOutlinePainter(System.Drawing.Drawing2D.GraphicsPath path, double offsetX, double offsetY)
    {
        _path = path;
        _offsetX = offsetX;
        _offsetY = offsetY;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentX = moveTo.X;
        _currentY = moveTo.Y;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        _path.AddLine(
            (float)(_currentX + _offsetX), (float)(_currentY + _offsetY),
            (float)(lineTo.X + _offsetX), (float)(lineTo.Y + _offsetY));
        _currentX = lineTo.X;
        _currentY = lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _path.AddBezier(
            (float)(_currentX + _offsetX), (float)(_currentY + _offsetY),
            (float)(curveTo.X1 + _offsetX), (float)(curveTo.Y1 + _offsetY),
            (float)(curveTo.X2 + _offsetX), (float)(curveTo.Y2 + _offsetY),
            (float)(curveTo.X3 + _offsetX), (float)(curveTo.Y3 + _offsetY));
        _currentX = curveTo.X3;
        _currentY = curveTo.Y3;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/rendered.png";

            // Input validation
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello World";

            // Get glyph identifiers for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            // Prepare bitmap
            int bitmapWidth = 800;
            int bitmapHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(bitmapWidth, bitmapHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);

            // Rendering parameters
            double startX = 20.0;
            double baselineY = 150.0;
            double currentX = startX;
            double baseAdvance = 50.0; // arbitrary fixed advance
            double kerningCoefficient = 1.4;

            GlyphId previousId = null;

            foreach (GlyphId gid in glyphIds)
            {
                // Compute advance with kerning
                double advance = baseAdvance;
                if (previousId != null)
                {
                    double kerning = font.Metrics.GetKerningValue(previousId, gid);
                    advance += kerning * kerningCoefficient;
                }

                // Render current glyph at (currentX, baselineY)
                var path = new System.Drawing.Drawing2D.GraphicsPath();
                var painter = new GlyphOutlinePainter(path, currentX, baselineY);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);
                graphics.FillPath(System.Drawing.Brushes.Black, path);

                // Move to next position
                currentX += advance;
                previousId = gid;
            }

            // Save PNG
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary
            Console.WriteLine($"Rendered \"{text}\" using font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
