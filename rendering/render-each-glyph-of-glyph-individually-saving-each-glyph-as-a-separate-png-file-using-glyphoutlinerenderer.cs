using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

class SimpleGlyphPainter : IGlyphOutlinePainter
{
    private System.Drawing.Drawing2D.GraphicsPath _path = new System.Drawing.Drawing2D.GraphicsPath();
    private System.Drawing.PointF _current;

    public System.Drawing.Drawing2D.GraphicsPath Path => _path;

    public void MoveTo(MoveTo moveTo)
    {
        _current = new System.Drawing.PointF((float)moveTo.X, (float)moveTo.Y);
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        var pt = new System.Drawing.PointF((float)lineTo.X, (float)lineTo.Y);
        _path.AddLine(_current, pt);
        _current = pt;
    }

    public void CurveTo(CurveTo curveTo)
    {
        var pt1 = new System.Drawing.PointF((float)curveTo.X1, (float)curveTo.Y1);
        var pt2 = new System.Drawing.PointF((float)curveTo.X2, (float)curveTo.Y2);
        var pt3 = new System.Drawing.PointF((float)curveTo.X3, (float)curveTo.Y3);
        _path.AddBezier(_current, pt1, pt2, pt3);
        _current = pt3;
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
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Glyph";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            for (int i = 0; i < glyphIds.Length; i++)
            {
                GlyphId gid = glyphIds[i];
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null) continue;

                var painter = new SimpleGlyphPainter();
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);

                var path = painter.Path;
                var bounds = path.GetBounds();

                int padding = 10;
                int width = (int)Math.Ceiling(bounds.Width) + 2 * padding;
                int height = (int)Math.Ceiling(bounds.Height) + 2 * padding;

                using var bitmap = new System.Drawing.Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using var graphics = System.Drawing.Graphics.FromImage(bitmap);
                graphics.Clear(System.Drawing.Color.White);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                var translate = new System.Drawing.Drawing2D.Matrix();
                translate.Translate(padding - bounds.X, padding - bounds.Y);
                path.Transform(translate);

                using var pen = new System.Drawing.Pen(System.Drawing.Color.Black);
                graphics.DrawPath(pen, path);

                string outputPath = Path.Combine(outputDir, $"glyph_{i}_{gid}.png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

                Console.WriteLine($"Saved glyph {i} (ID {gid}) to {outputPath}");
            }

            Console.WriteLine($"Rendered {glyphIds.Length} glyph(s) from font \"{font.FontName}\".");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
