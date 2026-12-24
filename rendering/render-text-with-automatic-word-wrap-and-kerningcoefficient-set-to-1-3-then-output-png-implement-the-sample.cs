using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            // Input font (must be one that works with RenderingUtils)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Output PNG
            string outputPath = "output/rendered.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the font
            Font font = Font.Open(FontType.OTF, inputPath);
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");

            // Text to render
            string text = "The quick brown fox jumps over the lazy dog. This is a sample text to demonstrate word wrap and kerning.";
            double fontSize = 48.0;
            int maxWidth = 800; // pixels, for automatic word wrap

            // Render the text to a PNG stream (word wrap handled by maxWidth)
            // Kerning coefficient of 1.3 is not directly exposed; the default rendering uses built‑in kerning.
            using Stream pngStream = RenderingUtils.DrawText(
                font,
                text,
                fontSize,
                (RenderingUtils.LineSpacingType)0, // default line spacing
                0,                                 // line spacing value (unused)
                maxWidth);

            // Save the PNG
            using FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            pngStream.CopyTo(fileStream);

            Console.WriteLine($"Rendered PNG saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
