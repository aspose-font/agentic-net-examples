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
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/metrics.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create FontFileDefinition with explicit "cff" extension
            var fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));

            // Create FontDefinition for CFF
            var fontDef = new FontDefinition(FontType.CFF, fileDef);

            // Open the font
            Font font = Font.Open(fontDef);
            var cffFont = (CffFont)font;

            // Prepare result container
            var result = new FontMetricsResult
            {
                FontName = cffFont.FontName,
                NumGlyphs = cffFont.NumGlyphs,
                Glyphs = new List<GlyphInfo>(),
                KerningPairs = new List<KerningInfo>()
            };

            // Characters to examine
            const string characters = "AVW";

            // Get glyph IDs for the characters
            GlyphId[] glyphIds = cffFont.GetGlyphsForText(characters);

            // Process each glyph
            foreach (var gid in glyphIds)
            {
                uint unicode = cffFont.Encoding.GidToUnicode(gid);
                double width = cffFont.Metrics.GetGlyphWidth(gid);

                result.Glyphs.Add(new GlyphInfo
                {
                    GlyphId = gid.ToString(),
                    Unicode = $"U+{unicode:X4}",
                    Width = width
                });
            }

            // Compute kerning for each pair of selected glyphs
            for (int i = 0; i < glyphIds.Length; i++)
            {
                for (int j = i + 1; j < glyphIds.Length; j++)
                {
                    double kerning = cffFont.Metrics.GetKerningValue(glyphIds[i], glyphIds[j]);
                    result.KerningPairs.Add(new KerningInfo
                    {
                        FirstGlyphId = glyphIds[i].ToString(),
                        SecondGlyphId = glyphIds[j].ToString(),
                        Kerning = kerning
                    });
                }
            }

            // Serialize to JSON and write to file
            var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"{cffFont.FontName} ({cffFont.NumGlyphs} glyphs) processed. Metrics saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    // Helper classes for JSON serialization
    class FontMetricsResult
    {
        public string FontName { get; set; }
        public int NumGlyphs { get; set; }
        public List<GlyphInfo> Glyphs { get; set; }
        public List<KerningInfo> KerningPairs { get; set; }
    }

    class GlyphInfo
    {
        public string GlyphId { get; set; }
        public string Unicode { get; set; }
        public double Width { get; set; }
    }

    class KerningInfo
    {
        public string FirstGlyphId { get; set; }
        public string SecondGlyphId { get; set; }
        public double Kerning { get; set; }
    }
}
