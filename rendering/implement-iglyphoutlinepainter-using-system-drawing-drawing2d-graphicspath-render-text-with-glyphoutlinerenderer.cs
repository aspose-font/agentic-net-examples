using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/rendered.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello, Aspose!";
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            // Create bitmap
            int bmpWidth = 800;
            int bmpHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(bmpWidth, bmpHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Rendering parameters
            double fontSize = 48.0; // points
            float penX = 10f;
            float penY = 150f; // baseline position

            foreach (GlyphId gid in glyphIds)
            {
                // Prepare a path for the glyph outline
                var path = new System.Drawing.Drawing2D.GraphicsPath();

                // Painter that records outline commands into the path
                var painter = new GraphicsPathPainter(path);
                var renderer = new GlyphOutlineRenderer(painter);

                // Render the glyph outline into the path
                renderer.RenderGlyph(font, gid);

                // Translate the glyph to the current pen position
                var translate = new System.Drawing.Drawing2D.Matrix();
                translate.Translate(penX, penY);
                path.Transform(translate);

                // Fill the glyph shape
                graphics.FillPath(System.Drawing.Brushes.Black, path);

                // Advance pen position (simple fixed advance)
                penX += (float)fontSize * 0.6f;
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary output
            Console.WriteLine($"Rendered text \"{text}\" to {outputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}

// Implementation of IGlyphOutlinePainter that records drawing commands into a GraphicsPath
class GraphicsPathPainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Drawing2D.GraphicsPath _path;
    private System.Drawing.PointF _currentPoint;

    public GraphicsPathPainter(System.Drawing.Drawing2D.GraphicsPath path)
    {
        _path = path;
        _currentPoint = new System.Drawing.PointF(0f, 0f);
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentPoint = new System.Drawing.PointF((float)moveTo.X, (float)moveTo.Y);
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        var pt = new System.Drawing.PointF((float)lineTo.X, (float)lineTo.Y);
        _path.AddLine(_currentPoint, pt);
        _currentPoint = pt;
    }

    public void CurveTo(CurveTo curveTo)
    {
        var pt1 = new System.Drawing.PointF((float)curveTo.X1, (float)curveTo.Y1);
        var pt2 = new System.Drawing.PointF((float)curveTo.X2, (float)curveTo.Y2);
        var pt3 = new System.Drawing.PointF((float)curveTo.X3, (float)curveTo.Y3);
        _path.AddBezier(_currentPoint, pt1, pt2, pt3);
        _currentPoint = pt3;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
    }
}
