using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using System.Drawing.Drawing2D;
using SysBitmap = System.Drawing.Bitmap;
using SysGraphics = System.Drawing.Graphics;
using SysGraphicsPath = System.Drawing.Drawing2D.GraphicsPath;
using SysPen = System.Drawing.Pen;
using SysColor = System.Drawing.Color;
using SysImageFormat = System.Drawing.Imaging.ImageFormat;

class SimpleGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly SysGraphicsPath _path;
    private readonly double _scaleX;
    private readonly double _scaleY;
    private double _offsetX;
    private double _offsetY;
    private double _prevX;
    private double _prevY;
    private bool _hasPrev;

    public SimpleGlyphOutlinePainter(SysGraphicsPath path, double scaleX, double scaleY)
    {
        _path = path;
        _scaleX = scaleX;
        _scaleY = scaleY;
    }

    public void SetOffset(double x, double y)
    {
        _offsetX = x;
        _offsetY = y;
        _hasPrev = false;
    }

    public void MoveTo(MoveTo moveTo)
    {
        double x = moveTo.X * _scaleX + _offsetX;
        double y = moveTo.Y * _scaleY + _offsetY;
        _prevX = x;
        _prevY = y;
        _hasPrev = true;
    }

    public void LineTo(LineTo lineTo)
    {
        double x = lineTo.X * _scaleX + _offsetX;
        double y = lineTo.Y * _scaleY + _offsetY;
        if (_hasPrev)
        {
            _path.AddLine((float)_prevX, (float)_prevY, (float)x, (float)y);
        }
        _prevX = x;
        _prevY = y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        double x1 = curveTo.X1 * _scaleX + _offsetX;
        double y1 = curveTo.Y1 * _scaleY + _offsetY;
        double x2 = curveTo.X2 * _scaleX + _offsetX;
        double y2 = curveTo.Y2 * _scaleY + _offsetY;
        double x3 = curveTo.X3 * _scaleX + _offsetX;
        double y3 = curveTo.Y3 * _scaleY + _offsetY;
        if (_hasPrev)
        {
            _path.AddBezier(
                (float)_prevX, (float)_prevY,
                (float)x1, (float)y1,
                (float)x2, (float)y2,
                (float)x3, (float)y3);
        }
        _prevX = x3;
        _prevY = y3;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _hasPrev = false;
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

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load font
            var fd = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render and rendering parameters
            string text = "Hello, World!";
            double fontSize = 72.0;               // points
            double scaleFactor = 1.5;             // custom scaling
            double kerningCoefficient = 1.2;      // scales advance + kerning

            // Prepare bitmap
            int bitmapWidth = 1200;
            int bitmapHeight = 200;
            using var bitmap = new SysBitmap(bitmapWidth, bitmapHeight);
            using var graphics = SysGraphics.FromImage(bitmap);
            graphics.Clear(SysColor.White);
            using var path = new SysGraphicsPath();

            // Painter
            var painter = new SimpleGlyphOutlinePainter(path, scaleFactor, scaleFactor);

            // Glyph processing
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();
            double penX = 0.0;
            double baselineY = fontSize; // simple baseline approximation
            GlyphId previousId = null;

            foreach (GlyphId gid in glyphIds)
            {
                // Set current offset for this glyph
                painter.SetOffset(penX, baselineY);

                // Render glyph outline
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph?.Path?.Segments != null)
                {
                    foreach (var segment in glyph.Path.Segments)
                    {
                        switch (segment)
                        {
                            case MoveTo m: painter.MoveTo(m); break;
                            case LineTo l: painter.LineTo(l); break;
                            case CurveTo c: painter.CurveTo(c); break;
                            case ClosePath cp: painter.ClosePath(); break;
                        }
                    }
                }

                // Advance calculation
                double advance = glyph?.WidthVectorX ?? 0.0;
                double kerning = 0.0;
                if (previousId != null)
                {
                    kerning = font.Metrics.GetKerningValue(previousId, gid);
                }
                double totalAdvance = (advance + kerning) * kerningCoefficient;
                penX += totalAdvance;
                previousId = gid;
            }

            // Draw accumulated path
            using var pen = new SysPen(SysColor.Black, 1);
            graphics.DrawPath(pen, path);

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save PNG
            bitmap.Save(outputPath, SysImageFormat.Png);

            // Summary
            Console.WriteLine($"Rendered \"{text}\" to {outputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
