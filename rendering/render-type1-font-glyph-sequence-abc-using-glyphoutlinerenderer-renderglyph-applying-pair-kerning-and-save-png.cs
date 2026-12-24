using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Gfx = System.Drawing.Graphics;
using Bitmap = System.Drawing.Bitmap;
using GraphicsPath = System.Drawing.Drawing2D.GraphicsPath;
using SmoothingMode = System.Drawing.Drawing2D.SmoothingMode;
using Color = System.Drawing.Color;
using ImageFormat = System.Drawing.Imaging.ImageFormat;
using PointF = System.Drawing.PointF;
using Brushes = System.Drawing.Brushes;

class SimpleGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly Gfx _graphics;
    private readonly GraphicsPath _path = new GraphicsPath();
    private PointF _lastPoint;

    public SimpleGlyphOutlinePainter(Gfx graphics)
    {
        _graphics = graphics;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _lastPoint = new PointF((float)moveTo.X, (float)moveTo.Y);
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        var pt = new PointF((float)lineTo.X, (float)lineTo.Y);
        _path.AddLine(_lastPoint, pt);
        _lastPoint = pt;
    }

    public void CurveTo(CurveTo curveTo)
    {
        var pt1 = new PointF((float)curveTo.X1, (float)curveTo.Y1);
        var pt2 = new PointF((float)curveTo.X2, (float)curveTo.Y2);
        var pt3 = new PointF((float)curveTo.X3, (float)curveTo.Y3);
        _path.AddBezier(_lastPoint, pt1, pt2, pt3);
        _lastPoint = pt3;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _graphics.FillPath(Brushes.Black, _path);
        _path.Reset();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/ABC.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get glyph identifiers for the text "ABC"
            GlyphId[] glyphIds = font.GetGlyphsForText("ABC");
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            // Prepare bitmap for rendering
            using var bitmap = new Bitmap(500, 200);
            using var graphics = Gfx.FromImage(bitmap);
            graphics.Clear(Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Create painter and renderer
            var painter = new SimpleGlyphOutlinePainter(graphics);
            var renderer = new GlyphOutlineRenderer(painter);

            // Simple horizontal layout (baseline at y = 150)
            float penX = 50f;
            float baselineY = 150f;
            foreach (var gid in glyphIds)
            {
                var state = graphics.Save();
                graphics.TranslateTransform(penX, baselineY);
                renderer.RenderGlyph(font, gid);
                graphics.Restore(state);

                // Advance pen position (fixed advance; kerning omitted)
                penX += 50f;
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
