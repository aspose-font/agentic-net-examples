using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

class GlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Drawing2D.GraphicsPath _path;
    private double _currentX;
    private double _currentY;

    public GlyphOutlinePainter()
    {
        _path = new System.Drawing.Drawing2D.GraphicsPath();
        _currentX = 0;
        _currentY = 0;
    }

    public System.Drawing.Drawing2D.GraphicsPath Path => _path;

    public void MoveTo(MoveTo moveTo)
    {
        _currentX = moveTo.X;
        _currentY = moveTo.Y;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        _path.AddLine(
            (float)_currentX, (float)_currentY,
            (float)lineTo.X, (float)lineTo.Y);
        _currentX = lineTo.X;
        _currentY = lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _path.AddBezier(
            (float)_currentX, (float)_currentY,
            (float)curveTo.X1, (float)curveTo.Y1,
            (float)curveTo.X2, (float)curveTo.Y2,
            (float)curveTo.X3, (float)curveTo.Y3);
        _currentX = curveTo.X3;
        _currentY = curveTo.Y3;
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
            // Input and output paths (hard‑coded)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/vertical_text.png";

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

            // Text to render (vertical)
            string text = "Hello";

            // Get glyph IDs for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            // Prepare bitmap
            int imageWidth = 200;
            int imageHeight = 500;
            using var bitmap = new System.Drawing.Bitmap(imageWidth, imageHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Rendering parameters
            double fontSize = 48; // not directly used but can influence scaling if needed
            float scale = (float)(fontSize / 1000.0); // approximate scaling factor (units per EM)

            // Vertical layout
            float lineHeight = 60f; // spacing between lines
            float startX = 50f;
            float startY = 50f;

            // Shadow offset
            float shadowOffsetX = 3f;
            float shadowOffsetY = 3f;
            var shadowBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(128, 0, 0, 0));
            var textBrush = new System.Drawing.SolidBrush(System.Drawing.Color.Black);

            for (int i = 0; i < glyphIds.Length; i++)
            {
                GlyphId gid = glyphIds[i];

                // Create painter and renderer for this glyph
                var painter = new GlyphOutlinePainter();
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);

                // Transform the path: scale, then translate to position
                var matrix = new System.Drawing.Drawing2D.Matrix();
                matrix.Scale(scale, -scale); // flip Y because font coordinates are Y‑up
                matrix.Translate(startX, startY + i * lineHeight, System.Drawing.Drawing2D.MatrixOrder.Append);
                painter.Path.Transform(matrix);

                // Draw shadow
                var shadowPath = (System.Drawing.Drawing2D.GraphicsPath)painter.Path.Clone();
                var shadowMatrix = new System.Drawing.Drawing2D.Matrix();
                shadowMatrix.Translate(shadowOffsetX, shadowOffsetY);
                shadowPath.Transform(shadowMatrix);
                graphics.FillPath(shadowBrush, shadowPath);
                shadowPath.Dispose();

                // Draw glyph
                graphics.FillPath(textBrush, painter.Path);
                painter.Path.Dispose();
            }

            // Save the image
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary
            Console.WriteLine($"Rendered vertical text \"{text}\" using font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
