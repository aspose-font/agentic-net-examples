using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;

class GlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Graphics _graphics;
    private readonly System.Drawing.Pen _pen;
    private System.Drawing.PointF _current;
    private bool _hasCurrent;

    public GlyphOutlinePainter(System.Drawing.Graphics graphics)
    {
        _graphics = graphics;
        _pen = new System.Drawing.Pen(System.Drawing.Color.Black, 1);
    }

    public void MoveTo(MoveTo moveTo)
    {
        _current = new System.Drawing.PointF((float)moveTo.X, (float)moveTo.Y);
        _hasCurrent = true;
    }

    public void LineTo(LineTo lineTo)
    {
        var pt = new System.Drawing.PointF((float)lineTo.X, (float)lineTo.Y);
        if (_hasCurrent)
        {
            _graphics.DrawLine(_pen, _current, pt);
        }
        _current = pt;
        _hasCurrent = true;
    }

    public void CurveTo(CurveTo curveTo)
    {
        var pt1 = new System.Drawing.PointF((float)curveTo.X1, (float)curveTo.Y1);
        var pt2 = new System.Drawing.PointF((float)curveTo.X2, (float)curveTo.Y2);
        var pt3 = new System.Drawing.PointF((float)curveTo.X3, (float)curveTo.Y3);
        if (_hasCurrent)
        {
            _graphics.DrawBezier(_pen, _current, pt1, pt2, pt3);
        }
        _current = pt3;
        _hasCurrent = true;
    }

    public void ClosePath()
    {
        // No action needed for simple line drawing
    }
}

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

            string outputPath = "output/glyphs.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fd = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Glyphs";
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            double fontSize = 72.0;
            double unitsPerEm = font.Metrics.UnitsPerEM;
            double scale = fontSize / unitsPerEm;
            double ascender = font.Metrics.Ascender;
            double descender = font.Metrics.Descender;
            double lineHeight = (ascender - descender) / unitsPerEm * fontSize;
            double spacing = 5.0;

            double totalWidth = 0.0;
            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                double advance = (glyph.WidthVectorX / unitsPerEm) * fontSize;
                totalWidth += advance + spacing;
            }

            int bmpWidth = (int)Math.Ceiling(totalWidth) + 20;
            int bmpHeight = (int)Math.Ceiling(lineHeight) + 20;

            using (var bitmap = new System.Drawing.Bitmap(bmpWidth, bmpHeight))
            {
                using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
                {
                    graphics.Clear(System.Drawing.Color.White);
                    var painter = new GlyphOutlinePainter(graphics);
                    var renderer = new GlyphOutlineRenderer(painter);

                    double cursorX = 10.0;
                    double baselineY = 10.0 + (ascender / unitsPerEm) * fontSize;

                    foreach (var gid in glyphIds)
                    {
                        Glyph glyph = font.GetGlyphById(gid);
                        double advance = (glyph.WidthVectorX / unitsPerEm) * fontSize;
                        var matrix = new TransformationMatrix(scale, 0, 0, scale, cursorX, baselineY);
                        renderer.RenderGlyph(font, gid, matrix);
                        cursorX += advance + spacing;
                    }

                    bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
                }
            }

            Console.WriteLine($"Rendered {text.Length} glyphs from '{font.FontName}' to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
