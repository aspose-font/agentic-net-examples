using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;

class SimpleGlyphOutlinePainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Drawing2D.GraphicsPath _path = new System.Drawing.Drawing2D.GraphicsPath();
    private double _lastX;
    private double _lastY;
    private bool _hasCurrentPoint = false;

    public System.Drawing.Drawing2D.GraphicsPath Path => _path;

    public void MoveTo(MoveTo moveTo)
    {
        _lastX = moveTo.X;
        _lastY = moveTo.Y;
        _hasCurrentPoint = true;
        _path.StartFigure();
    }

    public void LineTo(LineTo lineTo)
    {
        if (!_hasCurrentPoint)
        {
            _lastX = lineTo.X;
            _lastY = lineTo.Y;
            _hasCurrentPoint = true;
            _path.StartFigure();
            return;
        }

        _path.AddLine((float)_lastX, (float)_lastY, (float)lineTo.X, (float)lineTo.Y);
        _lastX = lineTo.X;
        _lastY = lineTo.Y;
    }

    public void CurveTo(CurveTo curveTo)
    {
        if (!_hasCurrentPoint)
        {
            _lastX = curveTo.X3;
            _lastY = curveTo.Y3;
            _hasCurrentPoint = true;
            _path.StartFigure();
            return;
        }

        _path.AddBezier(
            (float)_lastX, (float)_lastY,
            (float)curveTo.X1, (float)curveTo.Y1,
            (float)curveTo.X2, (float)curveTo.Y2,
            (float)curveTo.X3, (float)curveTo.Y3);
        _lastX = curveTo.X3;
        _lastY = curveTo.Y3;
    }

    public void ClosePath()
    {
        _path.CloseFigure();
        _hasCurrentPoint = false;
    }
}

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/result.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(
                FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            using (Stream imageStream = RenderingUtils.DrawText(font, "Hello World", 48))
            {
                using (var bitmap = new System.Drawing.Bitmap(imageStream))
                {
                    using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
                    {
                        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                        var brush = new System.Drawing.SolidBrush(
                            System.Drawing.Color.FromArgb(128, 0, 0, 255));

                        var sysFont = new System.Drawing.Font("Arial", 24, System.Drawing.FontStyle.Regular);
                        graphics.DrawString("Extra Text", sysFont, brush, new System.Drawing.PointF(10, 10));
                    }

                    bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
                }
            }

            Console.WriteLine($"Rendered with font {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
