using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;
using GdiBitmap = System.Drawing.Bitmap;
using GdiGraphics = System.Drawing.Graphics;
using GdiGraphicsPath = System.Drawing.Drawing2D.GraphicsPath;
using GdiMatrix = System.Drawing.Drawing2D.Matrix;
using GdiSolidBrush = System.Drawing.SolidBrush;
using GdiColor = System.Drawing.Color;
using GdiFont = System.Drawing.Font;
using GdiImageFormat = System.Drawing.Imaging.ImageFormat;
using GdiPointF = System.Drawing.PointF;
using GdiSmoothingMode = System.Drawing.Drawing2D.SmoothingMode;

class CustomGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly GdiGraphicsPath _path;
    private double _currentX;
    private double _currentY;

    public CustomGlyphOutlinePainter(GdiGraphicsPath path)
    {
        _path = path;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentX = moveTo.X;
        _currentY = moveTo.Y;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        _path.AddLine((float)_currentX, (float)_currentY, (float)lineTo.X, (float)lineTo.Y);
        _currentX = lineTo.X;
        _currentY = lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _path.AddBezier(
            (float)_currentX, (float)_currentY,
            (float)curveTo.X1, (float)curveTo.Y1,
            (float)curveTo.X2, (float)curveTo.Y2,
            (float)curveTo.X3, (float)curveTo.Y3);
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
        const string inputPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/rendered.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var fd = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            const string text = "Hello Aspose";
            double fontSize = 48.0; // points
            double unitsPerEm = font.Metrics?.UnitsPerEM ?? 1000.0;
            double scale = fontSize / unitsPerEm;

            int bitmapWidth = 800;
            int bitmapHeight = 200;
            using var bitmap = new GdiBitmap(bitmapWidth, bitmapHeight);
            using var graphics = GdiGraphics.FromImage(bitmap);
            graphics.Clear(GdiColor.Transparent);
            graphics.SmoothingMode = GdiSmoothingMode.AntiAlias;

            var mainPath = new GdiGraphicsPath();

            double penX = 0.0;
            double baselineY = fontSize; // simple baseline offset

            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null) continue;

                var tempPath = new GdiGraphicsPath();
                var painter = new CustomGlyphOutlinePainter(tempPath);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);

                if (tempPath.PointCount == 0) continue; // skip empty glyphs

                var matrix = new GdiMatrix();
                matrix.Scale((float)scale, (float)-scale);
                matrix.Translate((float)penX, (float)baselineY);
                tempPath.Transform(matrix);

                mainPath.AddPath(tempPath, false);

                penX += glyph.WidthVectorX * scale;
            }

            if (mainPath.PointCount > 0)
            {
                using var brush = new GdiSolidBrush(GdiColor.Black);
                graphics.FillPath(brush, mainPath);
            }

            using var overlayFont = new GdiFont("Arial", 24);
            using var overlayBrush = new GdiSolidBrush(GdiColor.FromArgb(128, GdiColor.Red));
            graphics.DrawString("Overlay Text", overlayFont, overlayBrush, new GdiPointF(10, 10));

            bitmap.Save(outputPath, GdiImageFormat.Png);

            Console.WriteLine($"Rendered text \"{text}\" using font {font.FontName} ({font.NumGlyphs} glyphs). Output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
