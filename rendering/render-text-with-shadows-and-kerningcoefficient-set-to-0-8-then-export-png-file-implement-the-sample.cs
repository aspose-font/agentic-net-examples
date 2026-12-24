using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;
using Aspose.Font.RenderingPath;

class CustomGlyphOutlinePainter : IGlyphOutlinePainter
{
    public void MoveTo(MoveTo moveTo)
    {
        // No custom drawing needed for this sample.
    }

    public void LineTo(LineTo lineTo)
    {
        // No custom drawing needed for this sample.
    }

    public void CurveTo(CurveTo curveTo)
    {
        // No custom drawing needed for this sample.
    }

    public void ClosePath()
    {
        // No custom drawing needed for this sample.
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input font (chosen to avoid known RenderingUtils issues)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Output PNG
            string outputPath = "output/rendered.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the font
            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to render
            string text = "Hello, World!";
            double fontSize = 48;
            double kerningCoefficient = 0.8; // Note: RenderingUtils handles kerning internally.

            // Render text to a bitmap stream
            Stream renderedStream = RenderingUtils.DrawText(font, text, fontSize);
            using (var baseBitmap = new System.Drawing.Bitmap(renderedStream))
            {
                int shadowOffset = 5;
                var finalBitmap = new System.Drawing.Bitmap(baseBitmap.Width + shadowOffset, baseBitmap.Height + shadowOffset);
                using (var g = System.Drawing.Graphics.FromImage(finalBitmap))
                {
                    g.Clear(System.Drawing.Color.Transparent);

                    // Draw shadow (black, slightly offset)
                    using (var shadowBmp = new System.Drawing.Bitmap(baseBitmap.Width, baseBitmap.Height))
                    {
                        using (var sg = System.Drawing.Graphics.FromImage(shadowBmp))
                        {
                            sg.Clear(System.Drawing.Color.Black);
                            sg.DrawImage(baseBitmap, 0, 0);
                        }
                        g.DrawImage(shadowBmp, shadowOffset, shadowOffset);
                    }

                    // Draw the original text on top
                    g.DrawImage(baseBitmap, 0, 0);
                }

                // Save the final PNG
                finalBitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
            }

            Console.WriteLine($"Rendered \"{text}\" using font {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
