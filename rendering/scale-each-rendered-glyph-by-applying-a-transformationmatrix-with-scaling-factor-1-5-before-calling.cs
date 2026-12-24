using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;
using System.Drawing.Drawing2D;

class GlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Graphics _graphics;
    private readonly GraphicsPath _path = new GraphicsPath();
    private double _cx, _cy;

    public GlyphOutlinePainter(System.Drawing.Graphics graphics)
    {
        _graphics = graphics;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _path.StartFigure();
        _cx = moveTo.X;
        _cy = moveTo.Y;
    }

    public void LineTo(LineTo lineTo)
    {
        _path.AddLine((float)_cx, (float)_cy, (float)lineTo.X, (float)lineTo.Y);
        _cx = lineTo.X;
        _cy = lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _path.AddBezier(
            (float)_cx, (float)_cy,
            (float)curveTo.X1, (float)curveTo.Y1,
            (float)curveTo.X2, (float)curveTo.Y2,
            (float)curveTo.X3, (float)curveTo.Y3);
        _cx = curveTo.X3;
        _cy = curveTo.Y3;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _graphics.FillPath(System.Drawing.Brushes.Black, _path);
        _path.Reset();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths (hard‑coded)
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/rendered.png";

            // Verify input file exists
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
            string text = "Hello World";

            // Get glyph identifiers for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            // Prepare bitmap
            int bmpWidth = 800;
            int bmpHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(bmpWidth, bmpHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Painter and renderer
            var painter = new GlyphOutlinePainter(graphics);
            double scaleFactor = 1.5;
            double penX = 0;
            double penY = 0; // baseline offset

            foreach (GlyphId gid in glyphIds)
            {
                // Build transformation matrix: scale then translate
                var matrix = new TransformationMatrix(
                    scaleFactor, 0,
                    0, scaleFactor,
                    penX, penY);

                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid, matrix);

                // Advance pen position using glyph's horizontal advance (WidthVectorX)
                Glyph glyph = font.GetGlyphById(gid);
                double advance = glyph?.WidthVectorX ?? 0;
                penX += advance * scaleFactor;
            }

            // Save the bitmap
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary
            Console.WriteLine($"Font: {font.FontName}, Glyphs: {font.NumGlyphs}, Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
