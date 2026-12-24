using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/glyphcount.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Load the TrueType font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            int glyphCount = ttfFont.NumGlyphs;

            // Example: get glyph IDs for a sample text, handling possible nulls
            string sampleText = "Hello, World!";
            GlyphId[] glyphIds = ttfFont.GetGlyphsForText(sampleText) ?? Array.Empty<GlyphId>();

            // Write results to output file
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
            File.WriteAllText(outputPath,
                $"Font: {ttfFont.FontName}{Environment.NewLine}" +
                $"GlyphCount: {glyphCount}{Environment.NewLine}" +
                $"SampleTextGlyphs: {glyphIds.Length}");

            Console.WriteLine($"{ttfFont.FontName} ({glyphCount} glyphs) written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
