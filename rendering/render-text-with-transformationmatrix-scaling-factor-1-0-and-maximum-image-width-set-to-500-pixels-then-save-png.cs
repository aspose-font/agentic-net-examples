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
    private readonly System.Drawing.Drawing2D.GraphicsPath _path;
    private double _offsetX;
    private double _offsetY;
    private double _currentX;
    private double _currentY;

    public CustomGlyphOutlinePainter(System.Drawing.Drawing2D.GraphicsPath path)
    {
        _path = path;
    }

    public void SetOffset(double x, double y)
    {
        _offsetX = x;
        _offsetY = y;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentX = moveTo.X + _offsetX;
        _currentY = moveTo.Y + _offsetY;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        double x = lineTo.X + _offsetX;
        double y = lineTo.Y + _offsetY;
        _path.AddLine((float)_currentX, (float)_currentY, (float)x, (float)y);
        _currentX = x;
        _currentY = y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        double x1 = curveTo.X1 + _offsetX;
        double y1 = curveTo.Y1 + _offsetY;
        double x2 = curveTo.X2 + _offsetX;
        double y2 = curveTo.Y2 + _offsetY;
        double x3 = curveTo.X3 + _offsetX;
        double y3 = curveTo.Y3 + _offsetY;
        _path.AddBezier((float)_currentX, (float)_currentY,
                        (float)x1, (float)y1,
                        (float)x2, (float)y2,
                        (float)x3, (float)y3);
        _currentX = x3;
        _currentY = y3;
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
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/rendered.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fd = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello, Aspose!";
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            // Identity transformation matrix (scale 1.0)
            var matrix = new TransformationMatrix(1, 0, 0, 1, 0, 0);

            int imgWidth = 500;
            int imgHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(imgWidth, imgHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);

            using var path = new System.Drawing.Drawing2D.GraphicsPath();
            var painter = new CustomGlyphOutlinePainter(path);
            var renderer = new GlyphOutlineRenderer(painter);

            double cursorX = 0;
            foreach (var gid in glyphIds)
            {
                painter.SetOffset(cursorX, 0);
                renderer.RenderGlyph(font, gid);
                cursorX += 30; // simple fixed advance
            }

            graphics.DrawPath(System.Drawing.Pens.Black, path);

            using var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            bitmap.Save(fileStream, System.Drawing.Imaging.ImageFormat.Png);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
