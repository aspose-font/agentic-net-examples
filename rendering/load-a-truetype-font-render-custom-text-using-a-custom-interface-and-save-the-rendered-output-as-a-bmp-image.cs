using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Glyphs;
using System;
using System.IO;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using SysBitmap = System.Drawing.Bitmap;
using SysGraphics = System.Drawing.Graphics;
using SysPen = System.Drawing.Pen;
using SysColor = System.Drawing.Color;
using SysImage = System.Drawing.Image;
using SysImageFormat = System.Drawing.Imaging.ImageFormat;

class SimpleGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly SysGraphics _graphics;
    private readonly SysPen _pen;
    private float _lastX;
    private float _lastY;

    public SimpleGlyphOutlinePainter(SysGraphics graphics)
    {
        _graphics = graphics;
        _pen = new SysPen(SysColor.Black);
    }

    public void MoveTo(MoveTo moveTo)
    {
        _lastX = (float)moveTo.X;
        _lastY = (float)moveTo.Y;
    }

    public void LineTo(LineTo lineTo)
    {
        _graphics.DrawLine(_pen, _lastX, _lastY, (float)lineTo.X, (float)lineTo.Y);
        _lastX = (float)lineTo.X;
        _lastY = (float)lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        _graphics.DrawBezier(_pen,
            _lastX, _lastY,
            (float)curveTo.X1, (float)curveTo.Y1,
            (float)curveTo.X2, (float)curveTo.Y2,
            (float)curveTo.X3, (float)curveTo.Y3);
        _lastX = (float)curveTo.X3;
        _lastY = (float)curveTo.Y3;
    }

    public void ClosePath()
    {
        // No action needed for simple drawing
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
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/rendered.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fd = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello Aspose!";
            double fontSize = 48.0; // points (used as pixel size here)

            // Prepare bitmap
            int bitmapWidth = 800;
            int bitmapHeight = 200;
            using var bitmap = new SysBitmap(bitmapWidth, bitmapHeight);
            using var graphics = SysGraphics.FromImage(bitmap);
            graphics.Clear(SysColor.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Create painter and renderer
            var painter = new SimpleGlyphOutlinePainter(graphics);
            var renderer = new GlyphOutlineRenderer(painter);

            // Get glyph identifiers for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            // Simple layout: horizontal left‑to‑right
            float penX = 10f;                     // start margin
            float baseline = 150f;                // vertical position
            float scale = (float)(fontSize / 1000.0); // approximate scaling (units per EM ≈ 1000)

            foreach (GlyphId gid in glyphIds)
            {
                graphics.TranslateTransform(penX, baseline);
                graphics.ScaleTransform(scale, -scale); // invert Y axis for font coordinates

                renderer.RenderGlyph(font, gid);

                graphics.ResetTransform();

                penX += (float)(fontSize * 0.6); // simple advance approximation
            }

            // Save bitmap as BMP
            bitmap.Save(outputPath, SysImageFormat.Bmp);

            // Summary output
            Console.WriteLine($"Rendered \"{text}\" with font {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
