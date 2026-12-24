using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

class SimpleGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Drawing2D.GraphicsPath _path;
    private readonly TransformationMatrix _matrix;
    private double _lastX;
    private double _lastY;

    public SimpleGlyphOutlinePainter(System.Drawing.Drawing2D.GraphicsPath path, TransformationMatrix matrix)
    {
        _path = path;
        _matrix = matrix;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _matrix.Transform(moveTo.X, moveTo.Y, out double tx, out double ty);
        _path.StartFigure();
        _lastX = tx;
        _lastY = ty;
    }

    public void LineTo(LineTo lineTo)
    {
        _matrix.Transform(lineTo.X, lineTo.Y, out double tx, out double ty);
        _path.AddLine((float)_lastX, (float)_lastY, (float)tx, (float)ty);
        _lastX = tx;
        _lastY = ty;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _matrix.Transform(curveTo.X1, curveTo.Y1, out double cx1, out double cy1);
        _matrix.Transform(curveTo.X2, curveTo.Y2, out double cx2, out double cy2);
        _matrix.Transform(curveTo.X3, curveTo.Y3, out double ex, out double ey);
        _path.AddBezier((float)_lastX, (float)_lastY, (float)cx1, (float)cy1, (float)cx2, (float)cy2, (float)ex, (float)ey);
        _lastX = ex;
        _lastY = ey;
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

            string outputPath = "output/rendered.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "Hello, Aspose!";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            int imgWidth = 800;
            int imgHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(imgWidth, imgHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);

            double scale = 0.9;
            double kerningCoefficient = 1.0;
            double baselineY = 150.0;
            double currentX = 50.0;

            GlyphId previousId = null;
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
                double totalAdvance = (advance + kerning) * kerningCoefficient;

                var matrix = new TransformationMatrix(scale, 0, 0, scale, currentX, baselineY);
                using var path = new System.Drawing.Drawing2D.GraphicsPath();
                var painter = new SimpleGlyphOutlinePainter(path, matrix);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);
                graphics.FillPath(System.Drawing.Brushes.Black, path);

                currentX += totalAdvance * scale;
                previousId = gid;
            }

            using var outStream = new FileStream(outputPath, FileMode.Create);
            bitmap.Save(outStream, System.Drawing.Imaging.ImageFormat.Png);

            Console.WriteLine($"Rendered \"{text}\" using font {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
