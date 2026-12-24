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
using SysColor = System.Drawing.Color;
using SysSolidBrush = System.Drawing.SolidBrush;
using SysImageFormat = System.Drawing.Imaging.ImageFormat;
using SysGraphicsPath = System.Drawing.Drawing2D.GraphicsPath;
using SysMatrix = System.Drawing.Drawing2D.Matrix;

class GlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly SysGraphicsPath _path;
    private double _lastX;
    private double _lastY;
    private bool _hasCurrent;

    public GlyphOutlinePainter(SysGraphicsPath path)
    {
        _path = path;
        _hasCurrent = false;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _path.StartFigure();
        _lastX = moveTo.X;
        _lastY = moveTo.Y;
        _hasCurrent = true;
    }

    public void LineTo(LineTo lineTo)
    {
        if (_hasCurrent)
        {
            _path.AddLine((float)_lastX, (float)_lastY, (float)lineTo.X, (float)lineTo.Y);
            _lastX = lineTo.X;
            _lastY = lineTo.Y;
        }
        else
        {
            // If no current point, treat as a move
            _lastX = lineTo.X;
            _lastY = lineTo.Y;
            _hasCurrent = true;
            _path.StartFigure();
        }
    }

    public void CurveTo(CurveTo curveTo)
    {
        if (_hasCurrent)
        {
            _path.AddBezier(
                (float)_lastX, (float)_lastY,
                (float)curveTo.X1, (float)curveTo.Y1,
                (float)curveTo.X2, (float)curveTo.Y2,
                (float)curveTo.X3, (float)curveTo.Y3);
            _lastX = curveTo.X3;
            _lastY = curveTo.Y3;
        }
        else
        {
            // If no current point, start a new figure at the end point
            _lastX = curveTo.X3;
            _lastY = curveTo.Y3;
            _hasCurrent = true;
            _path.StartFigure();
        }
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _hasCurrent = false;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/rendered.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello\nWorld";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            int imgWidth = 800;
            int imgHeight = 300;
            using var bitmap = new SysBitmap(imgWidth, imgHeight);
            using var graphics = SysGraphics.FromImage(bitmap);
            graphics.Clear(SysColor.White);

            var path = new SysGraphicsPath();
            var painter = new GlyphOutlinePainter(path);
            var renderer = new GlyphOutlineRenderer(painter);

            double fontSize = 48.0; // points
            double dpi = 96.0;
            double unitsPerEm = 1000.0; // typical for OTF/CFF
            float scale = (float)((fontSize * dpi / 72.0) / unitsPerEm);

            float startX = 50f;
            float startY = 50f;
            float cursorX = startX;
            float baselineY = startY;

            // Compute line height in pixels (font size in points to pixels) plus 7‑pixel spacing
            float lineHeightPx = (float)(fontSize * dpi / 72.0) + 7f;
            int lineIndex = 0;

            foreach (char ch in text)
            {
                if (ch == '\n')
                {
                    lineIndex++;
                    cursorX = startX;
                    baselineY = startY + lineIndex * lineHeightPx;
                    continue;
                }

                GlyphId[] ids = font.GetGlyphsForText(ch.ToString());
                if (ids == null || ids.Length == 0) continue;
                GlyphId gid = ids[0];

                renderer.RenderGlyph(font, gid);

                var matrix = new SysMatrix();
                matrix.Scale(scale, -scale); // flip Y axis
                matrix.Translate(cursorX, baselineY);
                path.Transform(matrix);

                using var brush = new SysSolidBrush(SysColor.Black);
                graphics.FillPath(brush, path);
                path.Reset();

                // Approximate advance width (simple heuristic)
                cursorX += (float)(fontSize * 0.6);
            }

            bitmap.Save(outputPath, SysImageFormat.Png);

            Console.WriteLine($"Rendered text to {outputPath}");
            Console.WriteLine($"Font: {font.FontName}, Glyphs: {font.NumGlyphs}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
