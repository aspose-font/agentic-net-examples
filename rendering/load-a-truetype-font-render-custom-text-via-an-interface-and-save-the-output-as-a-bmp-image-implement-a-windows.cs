using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class SimpleGlyphPainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Graphics _graphics;
    private readonly GraphicsPath _path = new GraphicsPath();
    private float _offsetX;
    private float _offsetY;
    private double _lastX;
    private double _lastY;

    public SimpleGlyphPainter(System.Drawing.Graphics graphics)
    {
        _graphics = graphics;
    }

    public void SetOffset(float x, float y)
    {
        _offsetX = x;
        _offsetY = y;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _lastX = moveTo.X + _offsetX;
        _lastY = moveTo.Y + _offsetY;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        float x = (float)(lineTo.X + _offsetX);
        float y = (float)(lineTo.Y + _offsetY);
        _path.AddLine((float)_lastX, (float)_lastY, x, y);
        _lastX = lineTo.X + _offsetX;
        _lastY = lineTo.Y + _offsetY;
    }

    public void CurveTo(CurveTo curveTo)
    {
        float x1 = (float)(curveTo.X1 + _offsetX);
        float y1 = (float)(curveTo.Y1 + _offsetY);
        float x2 = (float)(curveTo.X2 + _offsetX);
        float y2 = (float)(curveTo.Y2 + _offsetY);
        float x3 = (float)(curveTo.X3 + _offsetX);
        float y3 = (float)(curveTo.Y3 + _offsetY);
        _path.AddBezier((float)_lastX, (float)_lastY, x1, y1, x2, y2, x3, y3);
        _lastX = curveTo.X3 + _offsetX;
        _lastY = curveTo.Y3 + _offsetY;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _graphics.FillPath(System.Drawing.Brushes.Black, _path);
        _path.Reset();
    }
}

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.woff2";
        const string outputPath = "output/rendered.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            using var bitmap = new System.Drawing.Bitmap(500, 200);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var painter = new SimpleGlyphPainter(graphics);
            var renderer = new GlyphOutlineRenderer(painter);

            float penX = 10f;
            float penY = 150f; // baseline position

            foreach (var gid in glyphIds)
            {
                painter.SetOffset(penX, penY);
                renderer.RenderGlyph(font, gid);
                penX += 40f; // simple fixed advance
            }

            bitmap.Save(outputPath, ImageFormat.Bmp);

            Console.WriteLine($"Rendered \"{text}\" using font {font.FontName} to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
