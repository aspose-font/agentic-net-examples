using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

class SimplePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Drawing2D.GraphicsPath _path;
    private readonly Aspose.Font.TransformationMatrix _matrix;
    private double _lastX;
    private double _lastY;
    private bool _hasLastPoint;

    public SimplePainter(System.Drawing.Drawing2D.GraphicsPath path, Aspose.Font.TransformationMatrix matrix)
    {
        _path = path;
        _matrix = matrix;
        _hasLastPoint = false;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _matrix.Transform(moveTo.X, moveTo.Y, out double tx, out double ty);
        _path.StartFigure();
        _lastX = tx;
        _lastY = ty;
        _hasLastPoint = true;
    }

    public void LineTo(LineTo lineTo)
    {
        _matrix.Transform(lineTo.X, lineTo.Y, out double tx, out double ty);
        if (_hasLastPoint)
        {
            _path.AddLine((float)_lastX, (float)_lastY, (float)tx, (float)ty);
        }
        else
        {
            _path.StartFigure();
        }
        _lastX = tx;
        _lastY = ty;
        _hasLastPoint = true;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _matrix.Transform(curveTo.X1, curveTo.Y1, out double tx1, out double ty1);
        _matrix.Transform(curveTo.X2, curveTo.Y2, out double tx2, out double ty2);
        _matrix.Transform(curveTo.X3, curveTo.Y3, out double tx3, out double ty3);
        if (_hasLastPoint)
        {
            _path.AddBezier(
                (float)_lastX, (float)_lastY,
                (float)tx1, (float)ty1,
                (float)tx2, (float)ty2,
                (float)tx3, (float)ty3);
        }
        else
        {
            _path.StartFigure();
        }
        _lastX = tx3;
        _lastY = ty3;
        _hasLastPoint = true;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _hasLastPoint = false;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input font (choose a font that can be rendered without errors)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Open the font
            var fd = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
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
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            // Prepare drawing objects
            int bitmapWidth = 800;
            int bitmapHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(bitmapWidth, bitmapHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var path = new System.Drawing.Drawing2D.GraphicsPath();

            // Transformation matrix with scaling factor 0.5
            var matrix = new Aspose.Font.TransformationMatrix(0.5, 0, 0, 0.5, 0, 0);
            var painter = new SimplePainter(path, matrix);
            var renderer = new GlyphOutlineRenderer(painter);

            // Render each glyph
            foreach (var gid in glyphIds)
            {
                renderer.RenderGlyph(font, gid);
            }

            // Draw the accumulated path
            graphics.DrawPath(System.Drawing.Pens.Black, path);

            // Output file
            string outputPath = "output/rendered.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            Console.WriteLine($"Rendered text \"{text}\" from font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
