using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Glyphs;

class GlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Graphics _graphics;
    private readonly System.Drawing.Brush _brush;
    private readonly System.Drawing.Drawing2D.GraphicsPath _path = new System.Drawing.Drawing2D.GraphicsPath();
    private System.Drawing.PointF _currentPoint;

    public GlyphOutlinePainter(System.Drawing.Graphics graphics, System.Drawing.Brush brush)
    {
        _graphics = graphics;
        _brush = brush;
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
        _graphics.FillPath(_brush, _path);
        _path.Reset();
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
            var fontDef = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello World!";
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            // Rendering parameters
            double fontSize = 72;               // points
            double kerningCoefficient = 1.1;    // custom kerning factor
            int bitmapWidth = 800;
            int bitmapHeight = 200;
            float startX = 20f;
            float baselineY = 150f;
            float advanceStep = (float)(fontSize * kerningCoefficient * 0.6); // rough estimate

            // Prepare bitmap
            using var bitmap = new System.Drawing.Bitmap(bitmapWidth, bitmapHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            graphics.Clear(System.Drawing.Color.White);

            // Brushes for characters (alternating colors)
            System.Drawing.Brush[] brushes = new System.Drawing.Brush[]
            {
                System.Drawing.Brushes.DarkBlue,
                System.Drawing.Brushes.DarkRed,
                System.Drawing.Brushes.DarkGreen,
                System.Drawing.Brushes.Purple
            };

            // Simple shadow brush
            using var shadowBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(80, System.Drawing.Color.Black));
            float shadowOffset = 2f;

            // Render each glyph
            float cursorX = startX;
            for (int i = 0; i < glyphIds.Length; i++)
            {
                GlyphId gid = glyphIds[i];
                System.Drawing.Brush mainBrush = brushes[i % brushes.Length];

                // Render shadow
                graphics.TranslateTransform(cursorX + shadowOffset, baselineY + shadowOffset);
                var shadowPainter = new GlyphOutlinePainter(graphics, shadowBrush);
                var shadowRenderer = new GlyphOutlineRenderer(shadowPainter);
                shadowRenderer.RenderGlyph(font, gid);
                graphics.ResetTransform();

                // Render main glyph
                graphics.TranslateTransform(cursorX, baselineY);
                var mainPainter = new GlyphOutlinePainter(graphics, mainBrush);
                var mainRenderer = new GlyphOutlineRenderer(mainPainter);
                mainRenderer.RenderGlyph(font, gid);
                graphics.ResetTransform();

                // Advance cursor
                cursorX += advanceStep;
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
