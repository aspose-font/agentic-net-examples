using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

// System.Drawing aliases (no using System.Drawing namespace)
using SysBitmap = System.Drawing.Bitmap;
using SysGraphics = System.Drawing.Graphics;
using SysGraphicsPath = System.Drawing.Drawing2D.GraphicsPath;
using SysMatrix = System.Drawing.Drawing2D.Matrix;
using SysBrushes = System.Drawing.Brushes;
using SysColor = System.Drawing.Color;
using SysImageFormat = System.Drawing.Imaging.ImageFormat;
using SysSmoothingMode = System.Drawing.Drawing2D.SmoothingMode;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/rendered.png";

            // Input validation
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load font
            var fd = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello Aspose.Font rendering!";

            // Get glyph ids for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            // Rendering parameters
            int imageWidth = 750;
            int imageHeight = 200;
            double fontSize = 48.0; // points
            double unitsPerEm = 1000.0; // typical value for many fonts
            double scale = fontSize / unitsPerEm;
            double penX = 0.0;
            double penY = imageHeight * 0.75; // baseline Y

            // Create bitmap and graphics
            using SysBitmap bitmap = new SysBitmap(imageWidth, imageHeight);
            using SysGraphics graphics = SysGraphics.FromImage(bitmap);
            graphics.SmoothingMode = SysSmoothingMode.AntiAlias;

            // Fill background
            graphics.Clear(SysColor.White);
            graphics.FillRectangle(SysBrushes.LightGray, 0, 0, imageWidth, imageHeight);

            // Simple fixed advance (approximate)
            double advance = fontSize * 0.6;

            foreach (GlyphId gid in glyphIds)
            {
                // Wrap to next line if needed
                if (penX + advance > imageWidth)
                {
                    penX = 0.0;
                    penY += fontSize * 1.2; // line height
                }

                var painter = new SimpleGlyphOutlinePainter();
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);

                SysGraphicsPath path = painter.GetPath();

                // Scale from font units to pixels and flip Y axis
                var scaleMatrix = new SysMatrix((float)scale, 0, 0, -(float)scale, 0, 0);
                path.Transform(scaleMatrix);

                // Translate to current pen position and baseline
                var translateMatrix = new SysMatrix();
                translateMatrix.Translate((float)penX, (float)penY);
                path.Transform(translateMatrix);

                // Fill the glyph shape
                graphics.FillPath(SysBrushes.Black, path);

                // Advance pen
                penX += advance;
            }

            // Save PNG
            bitmap.Save(outputPath, SysImageFormat.Png);

            // Summary
            Console.WriteLine($"Rendered text \"{text}\" using font \"{font.FontName}\" and saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}

// Custom painter that records outline commands into a GraphicsPath
class SimpleGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly SysGraphicsPath _path = new SysGraphicsPath();
    private double _currentX;
    private double _currentY;

    public void MoveTo(MoveTo moveTo)
    {
        _currentX = moveTo.X;
        _currentY = moveTo.Y;
        _path.StartFigure();
        // Add a zero‑length line to establish the start point
        _path.AddLine((float)_currentX, (float)_currentY, (float)_currentX, (float)_currentY);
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

    public SysGraphicsPath GetPath()
    {
        return _path;
    }
}
