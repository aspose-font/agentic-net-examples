using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Glyphs;

class CustomGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Drawing2D.GraphicsPath _path;
    private double _x;
    private double _y;

    public CustomGlyphOutlinePainter(System.Drawing.Drawing2D.GraphicsPath path)
    {
        _path = path;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _x = moveTo.X;
        _y = moveTo.Y;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        _path.AddLine((float)_x, (float)_y, (float)lineTo.X, (float)lineTo.Y);
        _x = lineTo.X;
        _y = lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _path.AddBezier(
            (float)_x, (float)_y,
            (float)curveTo.X1, (float)curveTo.Y1,
            (float)curveTo.X2, (float)curveTo.Y2,
            (float)curveTo.X3, (float)curveTo.Y3);
        _x = curveTo.X3;
        _y = curveTo.Y3;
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
            // Hard‑coded paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/vertical_text.png";

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Open the font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render vertically
            string text = "Hello";

            // Get glyph identifiers for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            // Rendering parameters
            double fontSizePoints = 48.0;          // points
            double dpi = 96.0;                     // screen DPI
            double fontSizePixels = fontSizePoints * dpi / 72.0;
            double lineSpacingPixels = 14.0;       // required line spacing
            double unitsPerEm = 1000.0;            // typical value for OTF/TrueType

            // Bitmap size calculation
            int bitmapWidth = 200;
            int bitmapHeight = (int)Math.Ceiling(glyphIds.Length * (fontSizePixels + lineSpacingPixels)) + 20;
            var bitmap = new System.Drawing.Bitmap(bitmapWidth, bitmapHeight);
            var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Scaling factor from font units to pixels
            double scale = fontSizePixels / unitsPerEm;

            // Render each glyph vertically
            for (int i = 0; i < glyphIds.Length; i++)
            {
                var path = new System.Drawing.Drawing2D.GraphicsPath();
                var painter = new CustomGlyphOutlinePainter(path);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, glyphIds[i]);

                // Apply scaling (Y axis inverted)
                var scaleMatrix = new System.Drawing.Drawing2D.Matrix(
                    (float)scale, 0,
                    0, (float)-scale,
                    0, 0);
                path.Transform(scaleMatrix);

                // Translate to the proper vertical position
                float offsetX = 50f;
                float offsetY = (float)(10 + i * (fontSizePixels + lineSpacingPixels) + fontSizePixels);
                var translateMatrix = new System.Drawing.Drawing2D.Matrix();
                translateMatrix.Translate(offsetX, offsetY);
                path.Transform(translateMatrix);

                // Draw the glyph
                graphics.FillPath(System.Drawing.Brushes.Black, path);
            }

            // Save the PNG
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary output
            Console.WriteLine($"Rendered vertical text \"{text}\" to {outputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
