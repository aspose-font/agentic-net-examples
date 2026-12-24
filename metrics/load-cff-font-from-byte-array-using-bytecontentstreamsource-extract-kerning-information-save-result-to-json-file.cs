using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputCffPath = "samples/Montserrat-Regular.cff";
            string outputJsonPath = "output/kerning.json";

            // Verify input file exists
            if (!File.Exists(inputCffPath))
            {
                Console.Error.WriteLine($"File not found: {inputCffPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputJsonPath));

            // Load CFF font from byte array
            byte[] fontBytes = File.ReadAllBytes(inputCffPath);
            var streamSource = new ByteContentStreamSource(fontBytes);
            var fileDef = new FontFileDefinition("cff", streamSource);
            var fontDef = new FontDefinition(FontType.CFF, fileDef);
            Font font = Font.Open(fontDef);

            // Prepare character pairs to query kerning for
            string[] pairs = new string[]
            {
                "AV",
                "To",
                "WA",
                "AA"
            };

            var kerningResults = new List<object>();

            foreach (var pair in pairs)
            {
                if (pair.Length != 2) continue;

                char ch1 = pair[0];
                char ch2 = pair[1];

                // Map characters to glyph IDs
                GlyphId gid1 = font.Encoding.UnicodeToGid(ch1);
                GlyphId gid2 = font.Encoding.UnicodeToGid(ch2);

                // Verify glyphs exist
                Glyph glyph1 = font.GlyphAccessor.GetGlyphById(gid1);
                Glyph glyph2 = font.GlyphAccessor.GetGlyphById(gid2);

                if (glyph1 == null || glyph2 == null)
                {
                    // Skip missing glyphs
                    continue;
                }

                // Get kerning value (may be zero or negative)
                double kerning = font.Metrics.GetKerningValue(gid1, gid2);

                kerningResults.Add(new
                {
                    Pair = pair,
                    FirstChar = ch1.ToString(),
                    SecondChar = ch2.ToString(),
                    Kerning = kerning
                });
            }

            // Serialize results to JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(kerningResults, jsonOptions);
            File.WriteAllText(outputJsonPath, json);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Kerning data saved to {outputJsonPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
