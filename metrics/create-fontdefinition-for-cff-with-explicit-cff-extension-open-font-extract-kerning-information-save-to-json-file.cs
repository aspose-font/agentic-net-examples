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
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/kerning.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);

            var encoding = font.Encoding;
            var glyphAccessor = font.GlyphAccessor;

            string[] pairs = new[] { "AV", "To", "WA", "AA" };
            var kerningData = new Dictionary<string, double>();

            foreach (var pair in pairs)
            {
                if (pair.Length != 2) continue;

                char ch1 = pair[0];
                char ch2 = pair[1];

                GlyphId gid1 = encoding.UnicodeToGid((uint)ch1);
                GlyphId gid2 = encoding.UnicodeToGid((uint)ch2);

                Glyph glyph1 = font.GetGlyphById(gid1);
                Glyph glyph2 = font.GetGlyphById(gid2);

                if (glyph1 == null || glyph2 == null)
                {
                    // Skip missing glyphs
                    continue;
                }

                double kerning = font.Metrics.GetKerningValue(gid1, gid2);
                kerningData[pair] = kerning;
            }

            string json = JsonSerializer.Serialize(kerningData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - kerning data saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
