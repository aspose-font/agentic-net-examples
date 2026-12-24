using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/width.json";

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Sentence to measure
            string sentence = "Hello, World!";

            // Get glyph IDs for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(sentence);
            double totalWidth = 0.0;

            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    // Missing glyph, skip
                    continue;
                }

                totalWidth += glyph.WidthVectorX;
            }

            // Prepare JSON output
            var result = new
            {
                sentence = sentence,
                totalWidth = totalWidth
            };
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Write JSON file
            File.WriteAllText(outputPath, json);

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
