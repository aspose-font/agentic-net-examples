using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/latin_summary.json";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            int totalGlyphs = glyphIds.Length;
            int latinCount = 0;
            int nonLatinCount = 0;
            int missingCount = 0;

            // Process each glyph
            foreach (var gid in glyphIds)
            {
                uint unicode = 0;
                if (font.Encoding != null)
                {
                    unicode = font.Encoding.GidToUnicode(gid);
                }

                if (unicode == 0)
                {
                    missingCount++;
                }
                else if (unicode <= 0x024F) // Basic Latin + Latin-1 Supplement + Latin Extended-A/B
                {
                    latinCount++;
                }
                else
                {
                    nonLatinCount++;
                }
            }

            // Prepare JSON result
            var result = new
            {
                FontName = font.FontName,
                TotalGlyphs = totalGlyphs,
                LatinGlyphs = latinCount,
                NonLatinGlyphs = nonLatinCount,
                MissingGlyphs = missingCount
            };

            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"{font.FontName}: {latinCount} Latin glyphs, {nonLatinCount} non‑Latin glyphs, {missingCount} missing. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
