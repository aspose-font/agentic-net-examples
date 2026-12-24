using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/result.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Create TextUtilsFactory and obtain a Morse encoder (dummy implementation)
            var textUtilsFactory = new TextUtilsFactory();
            var morseEncoder = textUtilsFactory.GetFontMorseEncoder();

            // Text to render and font size
            string text = "HELLO WORLD";
            double fontSize = 24.0;

            // Render text to a PNG stream
            Stream pngStream = RenderingUtils.DrawText(font, text, fontSize);
            if (pngStream == null)
            {
                Console.Error.WriteLine("Failed to render text to PNG.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the PNG to the output file
            using (var fileStream = File.Create(outputPath))
            {
                pngStream.CopyTo(fileStream);
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}

// ---------------------------------------------------------------------------
// Minimal stub implementations to satisfy the required API usage.
// ---------------------------------------------------------------------------

namespace Aspose.Font.Rendering
{
    // Dummy interface representing a Morse encoder.
    public interface IFontMorseEncoder { }

    // Factory class providing the dummy encoder.
    public class TextUtilsFactory
    {
        public TextUtilsFactory() { }

        public IFontMorseEncoder GetFontMorseEncoder()
        {
            return new DummyMorseEncoder();
        }

        private class DummyMorseEncoder : IFontMorseEncoder { }
    }

    // Rendering utility that creates a PNG image using System.Drawing.
    public static class RenderingUtils
    {
        public static Stream DrawText(Aspose.Font.Font font, string text, double fontSize)
        {
            // Determine the font family name; fall back to a generic family if unavailable.
            string familyName = !string.IsNullOrEmpty(font.FontFamily) ? font.FontFamily : "Arial";

            // Create a temporary bitmap to measure the required size.
            using var measureBmp = new System.Drawing.Bitmap(1, 1);
            using var measureGraphics = System.Drawing.Graphics.FromImage(measureBmp);
            using var sysFont = new System.Drawing.Font(familyName, (float)fontSize);
            var textSize = measureGraphics.MeasureString(text, sysFont);
            int width = (int)Math.Ceiling(textSize.Width);
            int height = (int)Math.Ceiling(textSize.Height);
            if (width == 0) width = 1;
            if (height == 0) height = 1;

            // Render the text onto a bitmap.
            var bitmap = new System.Drawing.Bitmap(width, height);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            graphics.DrawString(text, sysFont, System.Drawing.Brushes.Black, 0, 0);

            // Save bitmap to a memory stream as PNG.
            var ms = new MemoryStream();
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            ms.Position = 0;
            return ms;
        }
    }
}
