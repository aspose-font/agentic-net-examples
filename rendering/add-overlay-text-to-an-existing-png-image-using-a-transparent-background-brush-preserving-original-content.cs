using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using SysDrawing = System.Drawing;
using SysDrawing2D = System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            const string fontPath = "samples/SourceCodePro-Regular.otf";
            const string outputPath = "output/result.png";

            if (!File.Exists(fontPath))
            {
                Console.Error.WriteLine($"File not found: {fontPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(fontPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            const string text = "Hello Aspose!";
            using Stream textStream = RenderingUtils.DrawText(font, text, 48);
            using SysDrawing.Image renderedImage = SysDrawing.Image.FromStream(textStream);

            // Create a base bitmap (white background)
            using var baseBitmap = new SysDrawing.Bitmap(400, 200, SysDrawing.Imaging.PixelFormat.Format32bppArgb);
            using (var g = SysDrawing.Graphics.FromImage(baseBitmap))
            {
                g.Clear(SysDrawing.Color.White);
                // Overlay the rendered text with transparent background
                g.DrawImage(renderedImage, new SysDrawing.Point(20, 80));
            }

            baseBitmap.Save(outputPath, SysDrawing.Imaging.ImageFormat.Png);

            Console.WriteLine($"Overlay text rendered with font '{font.FontName}' ({font.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}

// Sample custom painter implementing IGlyphOutlinePainter (not used in this demo)
public class CustomGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly SysDrawing.Graphics _graphics;
    private readonly SysDrawing2D.GraphicsPath _path = new();

    public CustomGlyphOutlinePainter(SysDrawing.Graphics graphics)
    {
        _graphics = graphics;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _path.StartFigure();
        _path.AddLine((float)moveTo.X, (float)moveTo.Y, (float)moveTo.X, (float)moveTo.Y);
    }

    public void LineTo(LineTo lineTo)
    {
        var last = _path.GetLastPoint();
        _path.AddLine(last.X, last.Y, (float)lineTo.X, (float)lineTo.Y);
    }

    public void CurveTo(CurveTo curveTo)
    {
        var last = _path.GetLastPoint();
        _path.AddBezier(
            last.X, last.Y,
            (float)curveTo.X1, (float)curveTo.Y1,
            (float)curveTo.X2, (float)curveTo.Y2,
            (float)curveTo.X3, (float)curveTo.Y3);
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        using var pen = new SysDrawing.Pen(SysDrawing.Color.Black, 1);
        _graphics.DrawPath(pen, _path);
        _path.Reset();
    }
}
