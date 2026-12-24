using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

class GradientGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Graphics _graphics;
    private readonly System.Drawing.Drawing2D.GraphicsPath _path;
    private readonly System.Drawing.Drawing2D.LinearGradientBrush _brush;
    private double _lastX;
    private double _lastY;
    private bool _hasCurrentPoint;

    public GradientGlyphOutlinePainter(System.Drawing.Graphics graphics, System.Drawing.RectangleF bounds)
    {
        _graphics = graphics;
        _path = new System.Drawing.Drawing2D.GraphicsPath();
        _brush = new System.Drawing.Drawing2D.LinearGradientBrush(
            bounds,
            System.Drawing.Color.Blue,
            System.Drawing.Color.Red,
            45f);
        _hasCurrentPoint = false;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _path.StartFigure();
        _lastX = moveTo.X;
        _lastY = moveTo.Y;
        _hasCurrentPoint = true;
    }

    public void LineTo(LineTo lineTo)
    {
        if (_hasCurrentPoint)
        {
            _path.AddLine(
                (float)_lastX, (float)_lastY,
                (float)lineTo.X, (float)lineTo.Y);
        }
        _lastX = lineTo.X;
        _lastY = lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        if (_hasCurrentPoint)
        {
            _path.AddBezier(
                (float)_lastX, (float)_lastY,
                (float)curveTo.X1, (float)curveTo.Y1,
                (float)curveTo.X2, (float)curveTo.Y2,
                (float)curveTo.X3, (float)curveTo.Y3);
        }
        _lastX = curveTo.X3;
        _lastY = curveTo.Y3;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _graphics.FillPath(_brush, _path);
        _path.Reset();
        _hasCurrentPoint = false;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello, Aspose!";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine("No glyphs extracted from text.");
                Environment.ExitCode = 1;
                return;
            }

            int bitmapWidth = 800;
            int bitmapHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(bitmapWidth, bitmapHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);

            var painter = new GradientGlyphOutlinePainter(
                graphics,
                new System.Drawing.RectangleF(0, 0, bitmapWidth, bitmapHeight));

            var renderer = new GlyphOutlineRenderer(painter);

            // Render each glyph sequentially (simple layout, no advance handling)
            foreach (var gid in glyphIds)
            {
                renderer.RenderGlyph(font, gid);
            }

            // Save the bitmap as PNG
            using var outStream = File.OpenWrite(outputPath);
            bitmap.Save(outStream, System.Drawing.Imaging.ImageFormat.Png);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
