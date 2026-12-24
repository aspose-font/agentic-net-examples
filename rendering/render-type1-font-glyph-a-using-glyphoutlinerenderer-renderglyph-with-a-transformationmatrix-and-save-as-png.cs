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
using SysBrushes = System.Drawing.Brushes;
using SysColor = System.Drawing.Color;
using SysImageFormat = System.Drawing.Imaging.ImageFormat;
using SysSmoothingMode = System.Drawing.Drawing2D.SmoothingMode;
using SysPointF = System.Drawing.PointF;

class GlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly SysGraphicsPath _path;

    public GlyphOutlinePainter(SysGraphicsPath path)
    {
        _path = path;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _path.StartFigure();
        _path.AddLine((float)moveTo.X, (float)moveTo.Y, (float)moveTo.X, (float)moveTo.Y);
    }

    public void LineTo(LineTo lineTo)
    {
        var last = _path.GetLastPoint();
        _path.AddLine(last, new SysPointF((float)lineTo.X, (float)lineTo.Y));
    }

    public void CurveTo(CurveTo curveTo)
    {
        var last = _path.GetLastPoint();
        _path.AddBezier(
            last,
            new SysPointF((float)curveTo.X1, (float)curveTo.Y1),
            new SysPointF((float)curveTo.X2, (float)curveTo.Y2),
            new SysPointF((float)curveTo.X3, (float)curveTo.Y3));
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
        const string outputPath = "output/A.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the CFF font (used because no Type1 font is available)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get glyph identifier for character 'A'
            GlyphId[] glyphIds = font.GetGlyphsForText("A");
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine("Glyph 'A' not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId glyphId = glyphIds[0];

            // Prepare drawing surface
            using var bitmap = new SysBitmap(200, 200);
            using var graphics = SysGraphics.FromImage(bitmap);
            graphics.Clear(SysColor.White);
            graphics.SmoothingMode = SysSmoothingMode.AntiAlias;

            using var path = new SysGraphicsPath();
            var painter = new GlyphOutlinePainter(path);
            var renderer = new GlyphOutlineRenderer(painter);

            // Apply a simple translation transformation
            var transform = new Aspose.Font.TransformationMatrix(1, 0, 0, 1, 50, 100);
            renderer.RenderGlyph(font, glyphId, transform);

            // Fill the rendered outline
            graphics.FillPath(SysBrushes.Black, path);

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save as PNG
            bitmap.Save(outputPath, SysImageFormat.Png);

            Console.WriteLine($"Rendered glyph 'A' from {Path.GetFileName(inputPath)} ({font.FontName}, {font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
