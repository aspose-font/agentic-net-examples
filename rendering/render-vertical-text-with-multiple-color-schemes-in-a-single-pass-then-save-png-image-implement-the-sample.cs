using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Sources;
using SysGraphics = System.Drawing.Graphics;
using SysBrush = System.Drawing.Brush;
using SysBitmap = System.Drawing.Bitmap;
using SysColor = System.Drawing.Color;
using SysGraphicsPath = System.Drawing.Drawing2D.GraphicsPath;

class GlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly SysGraphics _graphics;
    private readonly SysBrush _brush;
    private readonly float _offsetX;
    private readonly float _offsetY;
    private readonly float _scale;
    private readonly SysGraphicsPath _path = new SysGraphicsPath();
    private float _currentX;
    private float _currentY;

    public GlyphOutlinePainter(SysGraphics graphics, SysBrush brush, float offsetX, float offsetY, float scale)
    {
        _graphics = graphics;
        _brush = brush;
        _offsetX = offsetX;
        _offsetY = offsetY;
        _scale = scale;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentX = (float)(moveTo.X * _scale) + _offsetX;
        _currentY = (float)(moveTo.Y * _scale) + _offsetY;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        float x = (float)(lineTo.X * _scale) + _offsetX;
        float y = (float)(lineTo.Y * _scale) + _offsetY;
        _path.AddLine(_currentX, _currentY, x, y);
        _currentX = x;
        _currentY = y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        float x1 = (float)(curveTo.X1 * _scale) + _offsetX;
        float y1 = (float)(curveTo.Y1 * _scale) + _offsetY;
        float x2 = (float)(curveTo.X2 * _scale) + _offsetX;
        float y2 = (float)(curveTo.Y2 * _scale) + _offsetY;
        float x3 = (float)(curveTo.X3 * _scale) + _offsetX;
        float y3 = (float)(curveTo.Y3 * _scale) + _offsetY;
        _path.AddBezier(_currentX, _currentY, x1, y1, x2, y2, x3, y3);
        _currentX = x3;
        _currentY = y3;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _graphics.FillPath(_brush, _path);
        _path.Reset();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/vertical_text.png";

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

            string text = "Hello World";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            // Simple scaling: 1 point = 1 pixel for demonstration
            float scale = 1.0f;
            int imageWidth = 200;
            int lineHeight = (int)(font.Metrics.UnitsPerEM * scale) + 10;
            int imageHeight = lineHeight * glyphIds.Length + 20;

            using (var bitmap = new SysBitmap(imageWidth, imageHeight))
            using (var graphics = SysGraphics.FromImage(bitmap))
            {
                graphics.Clear(SysColor.White);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                float cursorY = 10f;
                for (int i = 0; i < glyphIds.Length; i++)
                {
                    GlyphId gid = glyphIds[i];

                    // Shadow
                    using (var shadowBrush = new System.Drawing.SolidBrush(SysColor.FromArgb(80, 0, 0, 0)))
                    {
                        var shadowPainter = new GlyphOutlinePainter(graphics, shadowBrush, 2f, cursorY + 2f, scale);
                        var shadowRenderer = new GlyphOutlineRenderer(shadowPainter);
                        shadowRenderer.RenderGlyph(font, gid);
                    }

                    // Main glyph with alternating colors
                    SysColor color = (i % 2 == 0) ? SysColor.Red : SysColor.Blue;
                    using (var brush = new System.Drawing.SolidBrush(color))
                    {
                        var painter = new GlyphOutlinePainter(graphics, brush, 0f, cursorY, scale);
                        var renderer = new GlyphOutlineRenderer(painter);
                        renderer.RenderGlyph(font, gid);
                    }

                    cursorY += lineHeight;
                }

                bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
            }

            Console.WriteLine($"Rendered text \"{text}\" using font \"{font.FontName}\" to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
