using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Cff;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths (hard‑coded)
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/metrics.json";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load font from byte array
            byte[] fontData = File.ReadAllBytes(inputPath);
            var streamSource = new ByteContentStreamSource(fontData);
            var fontDef = new FontDefinition(FontType.CFF, "cff", streamSource);
            Font font = Font.Open(fontDef);
            var cffFont = font as CffFont;
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to load CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access metrics (IFontMetrics)
            var metrics = cffFont.Metrics;
            if (metrics == null)
            {
                Console.Error.WriteLine("Metrics not available.");
                Environment.ExitCode = 1;
                return;
            }

            // Selected characters for glyph extraction
            string sampleText = "ABC";
            GlyphId[] glyphIds = font.GetGlyphsForText(sampleText);
            var glyphInfos = new List<object>();
            foreach (var gid in glyphIds)
            {
                if (gid == null) continue; // skip missing glyphs

                // Retrieve glyph width via metrics
                double width = metrics.GetGlyphWidth(gid);

                // Optionally access the glyph via GlyphAccessor (demonstration)
                var glyph = cffFont.GlyphAccessor.GetGlyphById(gid);
                // (glyph object not serialized; just ensuring accessor usage)

                glyphInfos.Add(new
                {
                    GlyphId = gid.ToString(),
                    Width = width
                });
            }

            // Kerning pairs to query
            string[] kerningPairs = new[] { "AV", "AT", "FA" };
            var kerningInfos = new List<object>();
            foreach (var pair in kerningPairs)
            {
                if (pair.Length != 2) continue;
                char first = pair[0];
                char second = pair[1];

                GlyphId gid1 = font.Encoding.UnicodeToGid(first);
                GlyphId gid2 = font.Encoding.UnicodeToGid(second);

                // Skip if either glyph is missing
                if (gid1 == null || gid2 == null) continue;

                double kerning = font.Metrics.GetKerningValue(gid1, gid2);
                kerningInfos.Add(new
                {
                    Pair = pair,
                    Value = kerning
                });
            }

            // Build result object
            var result = new
            {
                FontName = font.FontName,
                NumGlyphs = font.NumGlyphs,
                Glyphs = glyphInfos,
                Kerning = kerningInfos,
                OutputPath = outputPath
            };

            // Serialize to JSON and write file
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Metrics saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
