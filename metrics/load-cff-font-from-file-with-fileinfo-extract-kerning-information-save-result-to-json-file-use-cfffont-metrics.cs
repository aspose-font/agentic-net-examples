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
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/kerning.json";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load the CFF font using FileInfo
            var fontFileDef = new FontFileDefinition(new FileInfo(inputPath));
            var fontDef = new FontDefinition(FontType.CFF, fontFileDef);
            Font font = Font.Open(fontDef);

            // Prepare character pairs for kerning extraction
            var pairs = new List<(char first, char second)>
            {
                ('A', 'V'),
                ('A', 'W'),
                ('T', 'o'),
                ('L', 'y')
            };

            var kerningData = new Dictionary<string, double>();

            foreach (var (first, second) in pairs)
            {
                // Map characters to glyph IDs
                GlyphId gidFirst = font.Encoding.UnicodeToGid(first);
                GlyphId gidSecond = font.Encoding.UnicodeToGid(second);

                // If either glyph is missing, skip but record zero kerning
                double kerning = 0.0;
                try
                {
                    kerning = font.Metrics.GetKerningValue(gidFirst, gidSecond);
                }
                catch
                {
                    // Keep kerning as 0.0 for missing data
                }

                string key = $"{first}{second}";
                kerningData[key] = kerning;
            }

            // Serialize kerning data to JSON
            string json = JsonSerializer.Serialize(kerningData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - kerning data saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
