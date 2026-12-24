using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;

class DropShadowPainter : IGlyphOutlinePainter
{
    private readonly System.Drawing.Graphics _graphics;
    private readonly System.Drawing.Drawing2D.GraphicsPath _currentPath = new System.Drawing.Drawing2D.GraphicsPath();
    private readonly int _shadowOffset;
    private readonly System.Drawing.Brush _glyphBrush = System.Drawing.Brushes.Black;
    private readonly System.Drawing.Brush _shadowBrush = System.Drawing.Brushes.Gray;

    public DropShadowPainter(System.Drawing.Graphics graphics, int shadowOffset = 2)
    {
        _graphics = graphics;
        _shadowOffset = shadowOffset;
    }

    public void MoveTo(MoveTo moveTo)
    {
        _currentPath.StartFigure();
        _currentPath.AddLine((float)moveTo.X, (float)moveTo.Y, (float)moveTo.X, (float)moveTo.Y);
    }

    public void LineTo(LineTo lineTo)
    {
        var points = _currentPath.PathPoints;
        if (points.Length > 0)
        {
            var last = points[points.Length - 1];
            _currentPath.AddLine(last.X, last.Y, (float)lineTo.X, (float)lineTo.Y);
        }
    }

    public void CurveTo(CurveTo curveTo)
    {
        var points = _currentPath.PathPoints;
        if (points.Length > 0)
        {
            var last = points[points.Length - 1];
            _currentPath.AddBezier(
                last.X, last.Y,
                (float)curveTo.X1, (float)curveTo.Y1,
                (float)curveTo.X2, (float)curveTo.Y2,
                (float)curveTo.X3, (float)curveTo.Y3);
        }
    }

    public void ClosePath()
    {
        _currentPath.CloseFigure();

        using (var shadowPath = (System.Drawing.Drawing2D.GraphicsPath)_currentPath.Clone())
        {
            var matrix = new System.Drawing.Drawing2D.Matrix();
            matrix.Translate(_shadowOffset, _shadowOffset);
            shadowPath.Transform(matrix);
            _graphics.FillPath(_shadowBrush, shadowPath);
        }

        _graphics.FillPath(_glyphBrush, _currentPath);
        _currentPath.Reset();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/rendered.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");

            string text = "Hello, Aspose!";
            double fontSize = 48;

            using (Stream renderedStream = RenderingUtils.DrawText(font, text, fontSize))
            {
                using (var original = new System.Drawing.Bitmap(renderedStream))
                {
                    int shadowOffset = 4;
                    int finalWidth = original.Width + shadowOffset;
                    int finalHeight = original.Height + shadowOffset;

                    using (var finalBmp = new System.Drawing.Bitmap(finalWidth, finalHeight))
                    {
                        using (var g = System.Drawing.Graphics.FromImage(finalBmp))
                        {
                            g.Clear(System.Drawing.Color.White);

                            var shadowRect = new System.Drawing.Rectangle(shadowOffset, shadowOffset,
                                original.Width, original.Height);
                            var attr = new System.Drawing.Imaging.ImageAttributes();
                            var cm = new System.Drawing.Imaging.ColorMatrix(new float[][]
                            {
                                new float[]{0,0,0,0,0},
                                new float[]{0,0,0,0,0},
                                new float[]{0,0,0,0,0},
                                new float[]{0,0,0,0.5f,0},
                                new float[]{0,0,0,0,1}
                            });
                            attr.SetColorMatrix(cm);
                            g.DrawImage(original, shadowRect, 0, 0,
                                original.Width, original.Height, System.Drawing.GraphicsUnit.Pixel, attr);

                            g.DrawImage(original, 0, 0, original.Width, original.Height);
                        }

                        finalBmp.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
                    }
                }
            }

            Console.WriteLine($"Rendered PNG saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
