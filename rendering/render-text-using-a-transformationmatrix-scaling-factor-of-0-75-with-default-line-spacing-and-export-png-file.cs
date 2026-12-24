using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

class CustomGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Graphics _graphics;
    private readonly double _scale;
    private System.Drawing.Drawing2D.GraphicsPath _currentPath;
    private readonly System.Drawing.SolidBrush _brush = new System.Drawing.SolidBrush(System.Drawing.Color.Black);
    private float _currentX;
    private float _currentY;

    public CustomGlyphOutlinePainter(System.Drawing.Graphics graphics, double scale)
    {
        _graphics = graphics;
        _scale = scale;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentPath = new System.Drawing.Drawing2D.GraphicsPath();
        _currentPath.StartFigure();
        _currentX = (float)(moveTo.X * _scale);
        _currentY = (float)(moveTo.Y * _scale);
        // Start point – add a zero‑length line to set it
        _currentPath.AddLine(_currentX, _currentY, _currentX, _currentY);
    }

    public void LineTo(LineTo lineTo)
    {
        if (_currentPath == null) return;
        float x = (float)(lineTo.X * _scale);
        float y = (float)(lineTo.Y * _scale);
        _currentPath.AddLine(_currentX, _currentY, x, y);
        _currentX = x;
        _currentY = y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        if (_currentPath == null) return;
        float x1 = (float)(curveTo.X1 * _scale);
        float y1 = (float)(curveTo.Y1 * _scale);
        float x2 = (float)(curveTo.X2 * _scale);
        float y2 = (float)(curveTo.Y2 * _scale);
        float x3 = (float)(curveTo.X3 * _scale);
        float y3 = (float)(curveTo.Y3 * _scale);
        var start = new System.Drawing.PointF(_currentX, _currentY);
        var ctrl1 = new System.Drawing.PointF(x1, y1);
        var ctrl2 = new System.Drawing.PointF(x2, y2);
        var end   = new System.Drawing.PointF(x3, y3);
        _currentPath.AddBezier(start, ctrl1, ctrl2, end);
        _currentX = x3;
        _currentY = y3;
    }

    public void ClosePath()
    {
        if (_currentPath == null) return;
        _currentPath.CloseFigure();
        _graphics.FillPath(_brush, _currentPath);
        _currentPath.Dispose();
        _currentPath = null;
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
            string text = "Hello, Aspose!";

            // Get glyph identifiers for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            // Prepare bitmap
            int bitmapWidth = 800;
            int bitmapHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(bitmapWidth, bitmapHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);

            // Create painter with scaling factor 0.75
            double scaleFactor = 0.75;
            var painter = new CustomGlyphOutlinePainter(graphics, scaleFactor);
            var renderer = new GlyphOutlineRenderer(painter);

            // Render each glyph
            foreach (var gid in glyphIds)
            {
                renderer.RenderGlyph(font, gid);
            }

            // Save PNG
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary
            Console.WriteLine($"Rendered text \"{text}\" using font {font.FontName} ({font.NumGlyphs} glyphs). Output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
