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
    private readonly System.Drawing.Drawing2D.GraphicsPath _path;
    private readonly Aspose.Font.TransformationMatrix _matrix;
    private double _cx;
    private double _cy;

    public SimpleGlyphOutlinePainter(System.Drawing.Drawing2D.GraphicsPath path, Aspose.Font.TransformationMatrix matrix)
    {
        _path = path;
        _matrix = matrix;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _matrix.Transform(moveTo.X, moveTo.Y, out double tx, out double ty);
        _cx = tx;
        _cy = ty;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        _matrix.Transform(lineTo.X, lineTo.Y, out double tx, out double ty);
        _path.AddLine((float)_cx, (float)_cy, (float)tx, (float)ty);
        _cx = tx;
        _cy = ty;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _matrix.Transform(curveTo.X1, curveTo.Y1, out double tx1, out double ty1);
        _matrix.Transform(curveTo.X2, curveTo.Y2, out double tx2, out double ty2);
        _matrix.Transform(curveTo.X3, curveTo.Y3, out double tx3, out double ty3);
        _path.AddBezier((float)_cx, (float)_cy, (float)tx1, (float)ty1, (float)tx2, (float)ty2, (float)tx3, (float)ty3);
        _cx = tx3;
        _cy = ty3;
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
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/rendered.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the CFF font (used because no Type1 sample is available)
            Font font = Font.Open(FontType.CFF, new FileSystemStreamSource(inputPath));
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare text to render
            string text = "ABC";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            // Create bitmap and graphics surface
            using var bitmap = new System.Drawing.Bitmap(300, 200);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Create path and painter with translation matrix (30, 40)
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            var translationMatrix = new Aspose.Font.TransformationMatrix(1, 0, 0, 1, 30, 40);
            var painter = new SimpleGlyphOutlinePainter(path, translationMatrix);
            var renderer = new GlyphOutlineRenderer(painter);

            // Render each glyph
            foreach (var gid in glyphIds)
            {
                renderer.RenderGlyph(font, gid);
            }

            // Draw the accumulated path
            graphics.DrawPath(System.Drawing.Pens.Black, path);

            // Save PNG
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            Console.WriteLine($"Rendered {glyphIds.Length} glyph(s) from font \"{font.FontName}\" to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
