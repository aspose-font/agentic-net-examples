using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/kerning.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Characters to evaluate kerning for
            char firstChar = 'A';
            char secondChar = 'V';

            // Map characters to glyph IDs
            GlyphId firstGlyphId = font.Encoding.UnicodeToGid(firstChar);
            GlyphId secondGlyphId = font.Encoding.UnicodeToGid(secondChar);

            if (firstGlyphId == null || secondGlyphId == null)
            {
                Console.Error.WriteLine($"Missing glyph for one of the characters: '{firstChar}' or '{secondChar}'.");
                Environment.ExitCode = 1;
                return;
            }

            // Calculate kerning value
            double kerningValue = font.Metrics.GetKerningValue(firstGlyphId, secondGlyphId);

            // Write kerning value to output file
            File.WriteAllText(outputPath, kerningValue.ToString());

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Kerning between '{firstChar}' and '{secondChar}': {kerningValue} saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
