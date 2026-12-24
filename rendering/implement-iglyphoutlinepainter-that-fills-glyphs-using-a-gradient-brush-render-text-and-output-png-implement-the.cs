using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using GPath = System.Drawing.Drawing2D.GraphicsPath;
using G = System.Drawing.Graphics;
using Brush = System.Drawing.Drawing2D.LinearGradientBrush;
using Color = System.Drawing.Color;
using Rectangle = System.Drawing.Rectangle;
using Matrix = System.Drawing.Drawing2D.Matrix;
using SmoothingMode = System.Drawing.Drawing2D.SmoothingMode;

class GradientGlyphPainter : IGlyphOutlinePainter
{
    private readonly GPath _path;
    private float _currentX;
    private float _currentY;

    public GradientGlyphPainter(GPath path)
    {
        _path = path;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentX = (float)moveTo.X;
        _currentY = (float)moveTo.Y;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        _path.AddLine(_currentX, _currentY, (float)lineTo.X, (float)lineTo.Y);
        _currentX = (float)lineTo.X;
        _currentY = (float)lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _path.AddBezier(
            _currentX, _currentY,
            (float)curveTo.X1, (float)curveTo.Y1,
            (float)curveTo.X2, (float)curveTo.Y2,
            (float)curveTo.X3, (float)curveTo.Y3);
        _currentX = (float)curveTo.X3;
        _currentY = (float)curveTo.Y3;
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
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load the font
            var fd = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello, Aspose!";
            double fontSize = 48.0; // points

            // Prepare bitmap
            int bmpWidth = 800;
            int bmpHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(bmpWidth, bmpHeight);
            using var graphics = G.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var brush = new Brush(new Rectangle(0, 0, bmpWidth, bmpHeight), Color.Blue, Color.Red, 45f);

            // Baseline position
            float baselineY = 150f;
            // Scale factor from font units to pixels
            double scale = fontSize / font.Metrics.UnitsPerEM;

            // Get glyph IDs for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            float offsetX = 0f;

            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null) continue;

                using var path = new GPath();
                var painter = new GradientGlyphPainter(path);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);

                // Apply translation to position the glyph
                using var matrix = new Matrix();
                matrix.Translate(offsetX, baselineY);
                path.Transform(matrix);

                // Fill the glyph outline
                graphics.FillPath(brush, path);

                // Advance to next glyph
                double advance = glyph.WidthVectorX * scale;
                offsetX += (float)advance;
            }

            // Save the bitmap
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
