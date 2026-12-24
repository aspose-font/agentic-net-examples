using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create FontFileDefinition using FileInfo-derived extension
            var fileInfo = new FileInfo(inputPath);
            string fileExtension = fileInfo.Extension.TrimStart('.'); // e.g., "cff"
            var streamSource = new FileSystemStreamSource(inputPath);
            var fileDef = new FontFileDefinition(fileExtension, streamSource);
            var fontDef = new FontDefinition(FontType.CFF, fileDef);

            // Open the CFF font
            Font font = Font.Open(fontDef);
            // Cast to CffFont if needed (not required for metrics)
            // Extract kerning for selected character pairs
            var pairs = new (char first, char second)[]
            {
                ('A', 'V'),
                ('T', 'o'),
                ('W', 'A')
            };

            var kerningResults = new Dictionary<string, double>();

            foreach (var (first, second) in pairs)
            {
                // Obtain glyph IDs for the characters
                GlyphId gidFirst = font.Encoding.UnicodeToGid(first);
                GlyphId gidSecond = font.Encoding.UnicodeToGid(second);

                // If either glyph is missing, treat kerning as 0 and continue
                if (gidFirst == null || gidSecond == null)
                {
                    kerningResults[$"{first}{second}"] = 0;
                    continue;
                }

                // Get kerning value (may be zero, positive or negative)
                double kerning = font.Metrics.GetKerningValue(gidFirst, gidSecond);
                kerningResults[$"{first}{second}"] = kerning;
            }

            // Serialize results to JSON
            string json = JsonSerializer.Serialize(kerningResults, new JsonSerializerOptions { WriteIndented = true });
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
