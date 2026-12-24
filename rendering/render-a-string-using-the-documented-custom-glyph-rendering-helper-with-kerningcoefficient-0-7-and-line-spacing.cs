using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;
using SysDrawing = System.Drawing;
using SysGraphics = System.Drawing.Graphics;
using SysBitmap = System.Drawing.Bitmap;
using SysGraphicsPath = System.Drawing.Drawing2D.GraphicsPath;
using SysMatrix = System.Drawing.Drawing2D.Matrix;
using SysBrushes = System.Drawing.Brushes;
using SysImageFormat = System.Drawing.Imaging.ImageFormat;

public class CustomGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly SysGraphicsPath _path;
    private double _currentX;
    private double _currentY;

    public CustomGlyphOutlinePainter(SysGraphicsPath path)
    {
        _path = path;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentX = moveTo.X;
        _currentY = moveTo.Y;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        _path.AddLine((float)_currentX, (float)_currentY, (float)lineTo.X, (float)lineTo.Y);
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

public class Program
{
    public static void Main()
    {
        try
        {
            // Hard‑coded paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/rendered.png";

            // Input file existence check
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
                FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello, World!";
            double fontSize = 48.0; // points
            double kerningCoefficient = 0.7;
            double lineSpacingPixels = 11.0; // not used for single line but kept per requirement

            // Get glyph identifiers
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();
            if (glyphIds.Length == 0)
            {
                Console.Error.WriteLine("No glyphs found for the provided text.");
                Environment.ExitCode = 1;
                return;
            }

            // Metrics needed for scaling
            double unitsPerEm = font.Metrics.UnitsPerEM;
            double scale = fontSize / unitsPerEm;

            // Compute total width using kerning coefficient
            double totalAdvance = 0.0;
            double prevAdvance = 0.0;
            GlyphId prevId = null;
            foreach (GlyphId gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                double advance = glyph.WidthVectorX;
                if (prevId != null)
                {
                    double kerning = font.Metrics.GetKerningValue(prevId, gid);
                    advance = (prevAdvance + kerning) * kerningCoefficient;
                }
                totalAdvance += advance;
                prevAdvance = advance;
                prevId = gid;
            }

            int imgWidth = (int)Math.Ceiling(totalAdvance * scale) + 20; // padding
            int imgHeight = (int)Math.Ceiling(fontSize * 1.5) + 20; // padding

            // Create bitmap and graphics context
            using var bitmap = new SysBitmap(imgWidth, imgHeight);
            using var graphics = SysGraphics.FromImage(bitmap);
            graphics.Clear(SysDrawing.Color.White);

            // Baseline position (simple approximation)
            double baselineY = imgHeight - 10 - (fontSize * 0.2);

            // Render each glyph
            double cursorX = 10.0; // left padding
            prevId = null;
            prevAdvance = 0.0;

            foreach (GlyphId gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                double advance = glyph.WidthVectorX;
                if (prevId != null)
                {
                    double kerning = font.Metrics.GetKerningValue(prevId, gid);
                    advance = (prevAdvance + kerning) * kerningCoefficient;
                }

                // Build path for the glyph
                using var path = new SysGraphicsPath();
                var painter = new CustomGlyphOutlinePainter(path);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);

                // Transform: scale and translate to current position
                var matrix = new SysMatrix();
                matrix.Scale((float)scale, (float)-scale); // flip Y axis
                matrix.Translate((float)cursorX, (float)baselineY);
                path.Transform(matrix);

                // Fill the glyph
                graphics.FillPath(SysBrushes.Black, path);

                // Advance cursor
                cursorX += advance * scale;

                prevId = gid;
                prevAdvance = advance;
            }

            // Save PNG
            using var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            bitmap.Save(outStream, SysImageFormat.Png);

            // Summary
            Console.WriteLine($"Rendered \"{text}\" to {outputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
