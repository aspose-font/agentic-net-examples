using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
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
            var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello, Aspose!";

            // Get glyph identifiers for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text) ?? Array.Empty<GlyphId>();

            // Prepare bitmap
            int bitmapWidth = 800;
            int bitmapHeight = 200;
            using var bitmap = new System.Drawing.Bitmap(bitmapWidth, bitmapHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Path that will hold the combined glyph outlines
            using var combinedPath = new System.Drawing.Drawing2D.GraphicsPath();

            // Rendering parameters
            float penX = 20f;               // start X position
            float penY = 150f;              // baseline Y position
            double fontSize = 48.0;         // point size for scaling
            const float fixedAdvance = 40f;

            foreach (GlyphId gid in glyphIds)
            {
                // Painter for a single glyph with current offset
                var painter = new GlyphOutlinePainter(combinedPath, penX, penY);
                var renderer = new GlyphOutlineRenderer(painter);
                renderer.RenderGlyph(font, gid);

                // Advance penX by a fixed amount (simplified)
                penX += fixedAdvance;
            }

            // Draw the combined path onto the bitmap
            using var brush = new System.Drawing.SolidBrush(System.Drawing.Color.Black);
            graphics.FillPath(brush, combinedPath);

            // Save PNG
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary
            Console.WriteLine($"Rendered \"{text}\" using font {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    // Implementation of IGlyphOutlinePainter that records outline commands into a GraphicsPath
    private class GlyphOutlinePainter : IGlyphOutlinePainter
    {
        private readonly System.Drawing.Drawing2D.GraphicsPath _path;
        private readonly float _offsetX;
        private readonly float _offsetY;
        private float _lastX;
        private float _lastY;
        private bool _hasCurrentPoint;

        public GlyphOutlinePainter(System.Drawing.Drawing2D.GraphicsPath path, float offsetX, float offsetY)
        {
            _path = path;
            _offsetX = offsetX;
            _offsetY = offsetY;
            _hasCurrentPoint = false;
        }

        public void MoveTo(MoveTo moveTo)
        {
            _lastX = (float)moveTo.X + _offsetX;
            _lastY = (float)moveTo.Y + _offsetY;
            _hasCurrentPoint = true;
            _path.StartFigure();
        }

        public void LineTo(LineTo lineTo)
        {
            if (!_hasCurrentPoint)
            {
                // Start a new figure at the line's start point
                _lastX = (float)lineTo.X + _offsetX;
                _lastY = (float)lineTo.Y + _offsetY;
                _hasCurrentPoint = true;
                _path.StartFigure();
                return;
            }

            float x = (float)lineTo.X + _offsetX;
            float y = (float)lineTo.Y + _offsetY;
            _path.AddLine(_lastX, _lastY, x, y);
            _lastX = x;
            _lastY = y;
        }

        public void CurveTo(CurveTo curveTo)
        {
            if (!_hasCurrentPoint)
            {
                // Start a new figure at the first control point
                _lastX = (float)curveTo.X1 + _offsetX;
                _lastY = (float)curveTo.Y1 + _offsetY;
                _hasCurrentPoint = true;
                _path.StartFigure();
                return;
            }

            float x1 = (float)curveTo.X1 + _offsetX;
            float y1 = (float)curveTo.Y1 + _offsetY;
            float x2 = (float)curveTo.X2 + _offsetX;
            float y2 = (float)curveTo.Y2 + _offsetY;
            float x3 = (float)curveTo.X3 + _offsetX;
            float y3 = (float)curveTo.Y3 + _offsetY;

            _path.AddBezier(_lastX, _lastY, x1, y1, x2, y2, x3, y3);
            _lastX = x3;
            _lastY = y3;
        }

        public void ClosePath()
        {
            _path.CloseFigure();
            _hasCurrentPoint = false;
        }
    }
}
