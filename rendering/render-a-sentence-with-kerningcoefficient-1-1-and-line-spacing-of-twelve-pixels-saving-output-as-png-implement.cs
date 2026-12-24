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
    private readonly float _offsetX;
    private readonly float _offsetY;
    private readonly float _scale;
    private System.Drawing.PointF _currentPoint;

    public CustomGlyphOutlinePainter(System.Drawing.Drawing2D.GraphicsPath path, float offsetX, float offsetY, float scale)
    {
        _path = path;
        _offsetX = offsetX;
        _offsetY = offsetY;
        _scale = scale;
        _currentPoint = new System.Drawing.PointF(0, 0);
    }

    public void MoveTo(MoveTo moveTo)
    {
        float x = (float)(moveTo.X * _scale + _offsetX);
        float y = (float)(-moveTo.Y * _scale + _offsetY);
        _currentPoint = new System.Drawing.PointF(x, y);
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        float x = (float)(lineTo.X * _scale + _offsetX);
        float y = (float)(-lineTo.Y * _scale + _offsetY);
        _path.AddLine(_currentPoint.X, _currentPoint.Y, x, y);
        _currentPoint = new System.Drawing.PointF(x, y);
    }

    public void CurveTo(CurveTo curveTo)
    {
        float x1 = (float)(curveTo.X1 * _scale + _offsetX);
        float y1 = (float)(-curveTo.Y1 * _scale + _offsetY);
        float x2 = (float)(curveTo.X2 * _scale + _offsetX);
        float y2 = (float)(-curveTo.Y2 * _scale + _offsetY);
        float x3 = (float)(curveTo.X3 * _scale + _offsetX);
        float y3 = (float)(-curveTo.Y3 * _scale + _offsetY);
        _path.AddBezier(_currentPoint.X, _currentPoint.Y, x1, y1, x2, y2, x3, y3);
        _currentPoint = new System.Drawing.PointF(x3, y3);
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
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/rendered.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the font
            var fd = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello, World!";

            // Get glyph IDs for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            // Font metrics and scaling
            double unitsPerEm = font.Metrics.UnitsPerEM;
            double fontSizePoints = 48.0;
            double dpi = 96.0;
            double scale = (fontSizePoints * dpi / 72.0) / unitsPerEm; // font units -> pixels

            // Positioning parameters
            double kerningCoefficient = 1.1;
            double startX = 10.0;
            double baselineY = 100.0; // baseline position in pixels
            double currentX = startX;
            GlyphId previousId = null;

            // Prepare list of glyphs with their X positions
            var glyphPositions = new System.Collections.Generic.List<(GlyphId Id, double X)>();
            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null) continue;

                double advance = glyph.WidthVectorX;
                double kerning = 0.0;
                if (previousId != null)
                {
                    kerning = font.Metrics.GetKerningValue(previousId, gid);
                }

                double increment = (advance + kerning) * kerningCoefficient;
                glyphPositions.Add((gid, currentX));
                currentX += increment * scale;
                previousId = gid;
            }

            // Determine image size
            int imageWidth = (int)Math.Ceiling(currentX + 10);
            int imageHeight = 200;

            // Create bitmap and graphics objects
            using var bitmap = new System.Drawing.Bitmap(imageWidth, imageHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Render each glyph
            foreach (var (gid, posX) in glyphPositions)
            {
                var path = new System.Drawing.Drawing2D.GraphicsPath();
                var painter = new CustomGlyphOutlinePainter(
                    path,
                    (float)posX,
                    (float)baselineY,
                    (float)scale);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);
                graphics.FillPath(System.Drawing.Brushes.Black, path);
            }

            // Save the PNG
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary output
            Console.WriteLine($"Rendered \"{text}\" using {font.FontName} to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
