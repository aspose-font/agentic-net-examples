using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Cff;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/font_metrics.json";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Create FontDefinition for CFF using FileInfo-derived FileExtension
            var fileInfo = new FileInfo(inputPath);
            var fileDef = new FontFileDefinition(fileInfo);
            var fontDef = new FontDefinition(FontType.CFF, fileDef);
            Font baseFont = Font.Open(fontDef);
            var cffFont = baseFont as CffFont;
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to load the font as CFF.");
                Environment.ExitCode = 1;
                return;
            }

            // Gather glyph metrics
            GlyphId[] allGlyphIds = cffFont.GetAllGlyphIds();
            var glyphMetrics = new Dictionary<string, double>();
            var cffMetrics = (CffFontMetrics)cffFont.Metrics;

            foreach (GlyphId gid in allGlyphIds)
            {
                uint unicode = cffFont.Encoding.GidToUnicode(gid);
                string key = unicode != 0 ? char.ConvertFromUtf32((int)unicode) : gid.ToString();
                double width = cffMetrics.GetGlyphWidth(gid);
                glyphMetrics[key] = width;
            }

            // Kerning pairs to query
            string[] pairsToCheck = new[] { "AV", "To", "WA" };
            var kerningPairs = new List<object>();

            foreach (string pair in pairsToCheck)
            {
                if (pair.Length < 2) continue;

                uint u1 = pair[0];
                uint u2 = pair[1];
                GlyphId gid1 = cffFont.Encoding.UnicodeToGid(u1);
                GlyphId gid2 = cffFont.Encoding.UnicodeToGid(u2);
                double kerning = cffFont.Metrics.GetKerningValue(gid1, gid2);
                kerningPairs.Add(new { Pair = pair, Value = kerning });
            }

            // Prepare result object
            var result = new
            {
                FontName = cffFont.FontName,
                NumGlyphs = cffFont.NumGlyphs,
                GlyphMetrics = glyphMetrics,
                KerningPairs = kerningPairs
            };

            // Serialize to JSON
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Processed font \"{cffFont.FontName}\" ({cffFont.NumGlyphs} glyphs). Output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
