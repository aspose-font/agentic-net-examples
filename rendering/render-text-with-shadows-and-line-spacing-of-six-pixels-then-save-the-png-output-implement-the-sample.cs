using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using SysBitmap = System.Drawing.Bitmap;
using SysGraphics = System.Drawing.Graphics;
using SysGraphicsPath = System.Drawing.Drawing2D.GraphicsPath;
using SysMatrix = System.Drawing.Drawing2D.Matrix;
using SysBrushes = System.Drawing.Brushes;
using SysColor = System.Drawing.Color;
using SysImageFormat = System.Drawing.Imaging.ImageFormat;

class SimpleGlyphOutlinePainter : IGlyphOutlinePainter
{
    public SysGraphicsPath Path { get; } = new SysGraphicsPath();
    private double _lastX;
    private double _lastY;

    public void MoveTo(MoveTo moveTo)
    {
        Path.StartFigure();
        _lastX = moveTo.X;
        _lastY = moveTo.Y;
    }

    public void LineTo(LineTo lineTo)
    {
        Path.AddLine((float)_lastX, (float)_lastY, (float)lineTo.X, (float)lineTo.Y);
        _lastX = lineTo.X;
        _lastY = lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        Path.AddBezier(
            (float)_lastX, (float)_lastY,
            (float)curveTo.X1, (float)curveTo.Y1,
            (float)curveTo.X2, (float)curveTo.Y2,
            (float)curveTo.X3, (float)curveTo.Y3);
        _lastX = curveTo.X3;
        _lastY = curveTo.Y3;
    }

    public void ClosePath()
    {
        Path.CloseFigure();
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

            // Open the font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render (includes line break for spacing)
            string text = "Hello\nWorld";

            // Get glyph ids for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();
            int glyphPos = 0;

            // Rendering parameters
            double fontSizePoints = 48.0;          // point size
            double dpi = 96.0;                     // screen DPI
            double pixelSize = fontSizePoints * dpi / 72.0;
            double unitsPerEm = (double)font.Metrics.UnitsPerEM;
            double scale = pixelSize / unitsPerEm; // font units -> pixels
            double lineSpacingPixels = 6.0;        // required line spacing

            // Prepare bitmap
            int bitmapWidth = 800;
            int bitmapHeight = 200;
            using var bitmap = new SysBitmap(bitmapWidth, bitmapHeight);
            using var graphics = SysGraphics.FromImage(bitmap);
            graphics.Clear(SysColor.White);

            // Accumulate full path
            var fullPath = new SysGraphicsPath();

            double cursorX = 0.0;
            double cursorY = 0.0;
            double lineHeight = pixelSize; // approximate line height

            foreach (char ch in text)
            {
                if (ch == '\n')
                {
                    cursorX = 0.0;
                    cursorY += lineHeight + lineSpacingPixels;
                    continue;
                }

                if (glyphPos >= glyphIds.Length)
                    break;

                GlyphId gid = glyphIds[glyphPos++];
                var painter = new SimpleGlyphOutlinePainter();
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);

                // Scale glyph (font units -> pixels, Y flipped)
                var scaleMatrix = new SysMatrix((float)scale, 0, 0, (float)-scale, 0, 0);
                painter.Path.Transform(scaleMatrix);

                // Translate to current cursor position (baseline adjustment)
                var translateMatrix = new SysMatrix();
                translateMatrix.Translate((float)cursorX, (float)(cursorY + pixelSize));
                painter.Path.Transform(translateMatrix);

                // Add to overall path
                fullPath.AddPath(painter.Path, false);

                // Advance cursor by glyph's advance width
                Glyph glyph = font.GetGlyphById(gid);
                double advance = glyph?.WidthVectorX ?? 0.0;
                cursorX += advance * scale;
            }

            // Draw shadow (offset by 2 pixels)
            var shadowPath = (SysGraphicsPath)fullPath.Clone();
            var shadowOffset = new SysMatrix();
            shadowOffset.Translate(2f, 2f);
            shadowPath.Transform(shadowOffset);
            graphics.FillPath(SysBrushes.Gray, shadowPath);

            // Draw actual glyphs
            graphics.FillPath(SysBrushes.Black, fullPath);

            // Save PNG
            bitmap.Save(outputPath, SysImageFormat.Png);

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
