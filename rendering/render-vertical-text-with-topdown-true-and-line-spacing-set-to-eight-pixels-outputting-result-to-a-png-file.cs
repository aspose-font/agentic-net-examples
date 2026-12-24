using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

class GlyphPathPainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Drawing2D.GraphicsPath _path;
    private readonly double _scale;
    private readonly double _offsetX;
    private readonly double _offsetY;
    private double _currentX;
    private double _currentY;
    private bool _hasCurrent;

    public GlyphPathPainter(System.Drawing.Drawing2D.GraphicsPath path, double scale, double offsetX, double offsetY)
    {
        _path = path;
        _scale = scale;
        _offsetX = offsetX;
        _offsetY = offsetY;
        _hasCurrent = false;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentX = moveTo.X;
        _currentY = moveTo.Y;
        _hasCurrent = true;
        float x = (float)(_currentX * _scale + _offsetX);
        float y = (float)(_currentY * _scale + _offsetY);
        // Start a new figure; add a zero‑length line to set the start point.
        _path.StartFigure();
        _path.AddLine(x, y, x, y);
    }

    public void LineTo(LineTo lineTo)
    {
        if (!_hasCurrent) return;
        double newX = lineTo.X;
        double newY = lineTo.Y;
        float x1 = (float)(_currentX * _scale + _offsetX);
        float y1 = (float)(_currentY * _scale + _offsetY);
        float x2 = (float)(newX * _scale + _offsetX);
        float y2 = (float)(newY * _scale + _offsetY);
        _path.AddLine(x1, y1, x2, y2);
        _currentX = newX;
        _currentY = newY;
    }

    public void CurveTo(CurveTo curveTo)
    {
        if (!_hasCurrent) return;
        double cx1 = curveTo.X1;
        double cy1 = curveTo.Y1;
        double cx2 = curveTo.X2;
        double cy2 = curveTo.Y2;
        double x3 = curveTo.X3;
        double y3 = curveTo.Y3;

        float x0 = (float)(_currentX * _scale + _offsetX);
        float y0 = (float)(_currentY * _scale + _offsetY);
        float x1 = (float)(cx1 * _scale + _offsetX);
        float y1 = (float)(cy1 * _scale + _offsetY);
        float x2 = (float)(cx2 * _scale + _offsetX);
        float y2 = (float)(cy2 * _scale + _offsetY);
        float x3f = (float)(x3 * _scale + _offsetX);
        float y3f = (float)(y3 * _scale + _offsetY);

        _path.AddBezier(x0, y0, x1, y1, x2, y2, x3f, y3f);
        _currentX = x3;
        _currentY = y3;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _hasCurrent = false;
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input and output paths (hard‑coded)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/vertical_text.png";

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
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render (vertical)
            string text = "Hello World";

            // Get glyph identifiers for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            // Rendering parameters
            double fontSizePoints = 48.0;
            double dpi = 96.0;
            double fontSizePixels = fontSizePoints * dpi / 72.0; // convert points to pixels
            double unitsPerEm = 1000.0; // fallback value
            // Attempt to obtain UnitsPerEm from metrics if available
            try
            {
                var metrics = font.Metrics;
                var prop = metrics.GetType().GetProperty("UnitsPerEm");
                if (prop != null)
                {
                    var val = prop.GetValue(metrics);
                    if (val is int intVal && intVal > 0)
                        unitsPerEm = intVal;
                }
            }
            catch { /* ignore and keep fallback */ }

            double scale = fontSizePixels / unitsPerEm;
            int lineSpacingPixels = 8;
            int margin = 10;
            int bitmapWidth = 200;
            int bitmapHeight = margin * 2 + (int)(glyphIds.Length * (fontSizePixels + lineSpacingPixels));

            // Create bitmap and graphics objects
            using var bitmap = new System.Drawing.Bitmap(bitmapWidth, bitmapHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Render each glyph vertically
            for (int i = 0; i < glyphIds.Length; i++)
            {
                double offsetX = margin;
                double offsetY = margin + i * (fontSizePixels + lineSpacingPixels);

                using var path = new System.Drawing.Drawing2D.GraphicsPath();
                var painter = new GlyphPathPainter(path, scale, offsetX, offsetY);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, glyphIds[i]);

                graphics.FillPath(System.Drawing.Brushes.Black, path);
            }

            // Save bitmap to PNG file
            using var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            bitmap.Save(outStream, System.Drawing.Imaging.ImageFormat.Png);

            // Summary output
            Console.WriteLine($"Rendered {glyphIds.Length} glyphs from font \"{font.FontName}\" to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
