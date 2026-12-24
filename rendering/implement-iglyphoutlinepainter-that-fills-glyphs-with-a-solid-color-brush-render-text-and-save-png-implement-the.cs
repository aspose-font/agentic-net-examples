using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

class SimpleGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Graphics _graphics;
    private readonly System.Drawing.SolidBrush _brush;
    private System.Drawing.Drawing2D.GraphicsPath _path;
    private double _currentX;
    private double _currentY;

    public SimpleGlyphOutlinePainter(System.Drawing.Graphics graphics, System.Drawing.SolidBrush brush)
    {
        _graphics = graphics;
        _brush = brush;
        _path = new System.Drawing.Drawing2D.GraphicsPath();
    }

    public void MoveTo(MoveTo moveTo)
    {
        _path.StartFigure();
        _currentX = moveTo.X;
        _currentY = moveTo.Y;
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
        _graphics.FillPath(_brush, _path);
        _path.Dispose();
        _path = new System.Drawing.Drawing2D.GraphicsPath();
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hard‑coded paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/rendered.png";

            // Input validation
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load the font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello, Aspose!";

            // Get glyph ids for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            // Prepare bitmap
            int bitmapWidth = 800;
            int bitmapHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(bitmapWidth, bitmapHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);

            // Font size and scaling
            double fontSize = 72.0; // points
            double unitsPerEm = font.Metrics.UnitsPerEM;
            double scale = fontSize / unitsPerEm;

            // Set initial transform (baseline at (10,150), Y up)
            graphics.TranslateTransform(10f, 150f);
            graphics.ScaleTransform((float)scale, -(float)scale);

            // Painter and renderer
            using var brush = new System.Drawing.SolidBrush(System.Drawing.Color.Black);
            var painter = new SimpleGlyphOutlinePainter(graphics, brush);
            var renderer = new GlyphOutlineRenderer(painter);

            // Render each glyph
            foreach (var gid in glyphIds)
            {
                renderer.RenderGlyph(font, gid);
                Glyph glyph = font.GetGlyphById(gid);
                double advance = glyph?.WidthVectorX ?? 0.0;
                graphics.TranslateTransform((float)(advance * scale), 0f);
            }

            // Save PNG
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary
            Console.WriteLine($"Rendered text using font '{font.FontName}' ({font.NumGlyphs} glyphs). Output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
