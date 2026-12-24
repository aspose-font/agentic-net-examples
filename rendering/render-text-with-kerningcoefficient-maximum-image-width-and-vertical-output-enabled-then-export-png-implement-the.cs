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
    private float _lastX;
    private float _lastY;

    public CustomGlyphOutlinePainter(System.Drawing.Drawing2D.GraphicsPath path)
    {
        _path = path;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _lastX = (float)moveTo.X;
        _lastY = (float)moveTo.Y;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        _path.AddLine(_lastX, _lastY, (float)lineTo.X, (float)lineTo.Y);
        _lastX = (float)lineTo.X;
        _lastY = (float)lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _path.AddBezier(
            _lastX, _lastY,
            (float)curveTo.X1, (float)curveTo.Y1,
            (float)curveTo.X2, (float)curveTo.Y2,
            (float)curveTo.X3, (float)curveTo.Y3);
        _lastX = (float)curveTo.X3;
        _lastY = (float)curveTo.Y3;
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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fd = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render and rendering parameters
            string text = "Hello, World!";
            double fontSize = 48.0;
            double kerningCoefficient = 0.8; // scales (advance + kerning)
            int maxWidth = 500;               // maximum image width
            bool vertical = true;             // vertical layout

            // Obtain glyph identifiers for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            // Estimate image height (vertical layout) or width (horizontal)
            int imageWidth = maxWidth;
            int imageHeight = 0;
            double prevAdvance = 0.0;
            GlyphId prevId = null;

            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                double advance = glyph?.WidthVectorX ?? 0.0;

                if (prevId != null)
                {
                    double kerning = font.Metrics.GetKerningValue(prevId, gid);
                    double offset = (prevAdvance + kerning) * kerningCoefficient;
                    imageHeight += (int)Math.Ceiling(offset);
                }
                else
                {
                    // First glyph starts at origin
                }

                prevAdvance = advance;
                prevId = gid;
            }

            // Add space for the last glyph
            imageHeight += (int)Math.Ceiling(prevAdvance * kerningCoefficient);
            if (imageHeight < 1) imageHeight = 1;

            // Create bitmap
            using var bitmap = new System.Drawing.Bitmap(imageWidth, imageHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Rendering loop
            double x = 0.0;
            double y = 0.0;
            prevAdvance = 0.0;
            prevId = null;

            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                double advance = glyph?.WidthVectorX ?? 0.0;

                if (prevId != null)
                {
                    double kerning = font.Metrics.GetKerningValue(prevId, gid);
                    double offset = (prevAdvance + kerning) * kerningCoefficient;
                    if (vertical)
                        y += offset;
                    else
                        x += offset;
                }

                // Render current glyph into a temporary path
                var glyphPath = new System.Drawing.Drawing2D.GraphicsPath();
                var painter = new CustomGlyphOutlinePainter(glyphPath);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);

                // Apply translation to place the glyph
                var matrix = new System.Drawing.Drawing2D.Matrix();
                matrix.Translate((float)x, (float)y);
                glyphPath.Transform(matrix);

                // Draw the glyph
                graphics.FillPath(System.Drawing.Brushes.Black, glyphPath);

                // Update for next iteration
                prevAdvance = advance;
                prevId = gid;
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary output
            Console.WriteLine($"Rendered \"{text}\" using font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
