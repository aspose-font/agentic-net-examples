using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;
using SysBitmap = System.Drawing.Bitmap;
using SysGraphics = System.Drawing.Graphics;
using SysGraphicsPath = System.Drawing.Drawing2D.GraphicsPath;
using SysBrushes = System.Drawing.Brushes;
using SysColor = System.Drawing.Color;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/rendered.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fd = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            int bmpWidth = 800;
            int bmpHeight = 200;
            using var bitmap = new SysBitmap(bmpWidth, bmpHeight);
            using var graphics = SysGraphics.FromImage(bitmap);
            graphics.Clear(SysColor.White);

            string text = "Hello\nWorld";
            double fontSize = 48; // points
            double scaleFactor = 1.2;
            double lineSpacingPixels = 10;

            double startX = 10;
            double startY = 10 + fontSize * scaleFactor; // baseline for first line

            string[] lines = text.Split('\n');
            double currentY = startY;

            foreach (var line in lines)
            {
                double currentX = startX;
                GlyphId[] glyphIds = font.GetGlyphsForText(line);
                if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

                foreach (var gid in glyphIds)
                {
                    var painter = new GlyphOutlinePainter(graphics, currentX, currentY, scaleFactor);
                    var renderer = new GlyphOutlineRenderer(painter);
                    renderer.RenderGlyph(font, gid);
                    // Approximate advance width (not exact)
                    currentX += fontSize * 0.6 * scaleFactor;
                }

                currentY += fontSize * scaleFactor + lineSpacingPixels;
            }

            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            Console.WriteLine($"Rendered text saved to {outputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}

class GlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly SysGraphics _graphics;
    private readonly double _offsetX;
    private readonly double _offsetY;
    private readonly TransformationMatrix _matrix;
    private readonly SysGraphicsPath _path;

    public GlyphOutlinePainter(SysGraphics graphics, double offsetX, double offsetY, double scale)
    {
        _graphics = graphics;
        _offsetX = offsetX;
        _offsetY = offsetY;
        _matrix = new TransformationMatrix(scale, 0, 0, scale, 0, 0);
        _path = new SysGraphicsPath();
    }

    public void MoveTo(MoveTo moveTo)
    {
        _matrix.Transform(moveTo.X, moveTo.Y, out double tx, out double ty);
        float x = (float)(tx + _offsetX);
        float y = (float)(ty + _offsetY);
        _path.StartFigure();
        _path.AddLine(x, y, x, y);
    }

    public void LineTo(LineTo lineTo)
    {
        _matrix.Transform(lineTo.X, lineTo.Y, out double tx, out double ty);
        float x = (float)(tx + _offsetX);
        float y = (float)(ty + _offsetY);
        _path.AddLine(x, y, x, y);
    }

    public void CurveTo(CurveTo curveTo)
    {
        _matrix.Transform(curveTo.X1, curveTo.Y1, out double tx1, out double ty1);
        _matrix.Transform(curveTo.X2, curveTo.Y2, out double tx2, out double ty2);
        _matrix.Transform(curveTo.X3, curveTo.Y3, out double tx3, out double ty3);
        float x1 = (float)(tx1 + _offsetX);
        float y1 = (float)(ty1 + _offsetY);
        float x2 = (float)(tx2 + _offsetX);
        float y2 = (float)(ty2 + _offsetY);
        float x3 = (float)(tx3 + _offsetX);
        float y3 = (float)(ty3 + _offsetY);
        _path.AddBezier(x1, y1, x2, y2, x3, y3, x3, y3);
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _graphics.FillPath(SysBrushes.Black, _path);
        _path.Reset();
    }
}
