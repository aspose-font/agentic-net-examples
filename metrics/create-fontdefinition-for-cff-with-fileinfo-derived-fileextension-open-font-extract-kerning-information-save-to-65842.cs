using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Cff;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths (hard‑coded)
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/kerning.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create FontDefinition for CFF using FileInfo‑derived FileExtension
            var fileDef = new FontFileDefinition(new FileInfo(inputPath));
            var fontDef = new FontDefinition(FontType.CFF, fileDef);

            // Open the font
            Font font = Font.Open(fontDef);
            var cffFont = font as CffFont;
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to load CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Pairs of characters to query kerning for
            string[] pairs = { "AV", "To", "WA", "AA", "AB" };

            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Pair,Kerning");

                foreach (var pair in pairs)
                {
                    // Obtain glyph IDs for the two characters
                    GlyphId[] glyphIds = cffFont.GetGlyphsForText(pair);
                    if (glyphIds == null || glyphIds.Length != pair.Length)
                    {
                        // Missing glyph(s); record zero kerning
                        writer.WriteLine($"{pair},0");
                        continue;
                    }

                    GlyphId firstId = glyphIds[0];
                    GlyphId secondId = glyphIds[1];

                    // Compute kerning value (may be zero or negative)
                    double kerning = cffFont.Metrics.GetKerningValue(firstId, secondId);
                    writer.WriteLine($"{pair},{kerning}");
                }
            }

            Console.WriteLine($"Kerning data extracted for {pairs.Length} pairs and saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
