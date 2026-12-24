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
    private double _currentX;
    private double _currentY;

    public CustomGlyphOutlinePainter(System.Drawing.Drawing2D.GraphicsPath path)
    {
        _path = path;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentX = moveTo.X;
        _currentY = moveTo.Y;
        _path.StartFigure();
        _path.AddLine((float)_currentX, (float)_currentY, (float)_currentX, (float)_currentY);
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
        try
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

            var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello World!";
            double fontSize = 48;

            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            int bitmapWidth = 800;
            int bitmapHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(bitmapWidth, bitmapHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            System.Drawing.Color[] colors = new System.Drawing.Color[]
            {
                System.Drawing.Color.Red,
                System.Drawing.Color.Green,
                System.Drawing.Color.Blue,
                System.Drawing.Color.Orange,
                System.Drawing.Color.Purple,
                System.Drawing.Color.Brown,
                System.Drawing.Color.Magenta,
                System.Drawing.Color.Cyan
            };

            float penX = 10f;
            float baseline = 150f;

            for (int i = 0; i < glyphIds.Length; i++)
            {
                var gid = glyphIds[i];
                System.Drawing.Color color = colors[i % colors.Length];
                using var brush = new System.Drawing.SolidBrush(color);

                // Shadow
                var shadowPath = new System.Drawing.Drawing2D.GraphicsPath();
                var shadowPainter = new CustomGlyphOutlinePainter(shadowPath);
                var shadowRenderer = new GlyphOutlineRenderer(shadowPainter);
                shadowRenderer.RenderGlyph(font, gid);
                var shadowMatrix = new System.Drawing.Drawing2D.Matrix();
                shadowMatrix.Translate(penX + 2f, baseline + 2f);
                shadowPath.Transform(shadowMatrix);
                using var shadowBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(100, 0, 0, 0));
                graphics.FillPath(shadowBrush, shadowPath);
                shadowPath.Dispose();

                // Main glyph
                var glyphPath = new System.Drawing.Drawing2D.GraphicsPath();
                var painter = new CustomGlyphOutlinePainter(glyphPath);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);
                var matrix = new System.Drawing.Drawing2D.Matrix();
                matrix.Translate(penX, baseline);
                glyphPath.Transform(matrix);
                graphics.FillPath(brush, glyphPath);
                glyphPath.Dispose();

                penX += 40f;
            }

            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            Console.WriteLine($"Rendered \"{text}\" using font {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
