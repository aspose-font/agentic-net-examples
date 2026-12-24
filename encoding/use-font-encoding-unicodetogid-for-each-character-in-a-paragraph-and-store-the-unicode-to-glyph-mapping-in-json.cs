using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/mapping.json";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Verify the font provides an encoding (cmap)
            if (font.Encoding == null)
            {
                Console.Error.WriteLine("The selected font does not expose a character encoding (cmap).");
                Environment.ExitCode = 1;
                return;
            }

            // Paragraph to process
            string paragraph = "The quick brown fox jumps over 13 lazy dogs. こんにちは世界";

            // Prepare JSON mapping list
            var mappings = new List<Dictionary<string, string>>();

            int index = 0;
            int codePointCount = 0;
            while (index < paragraph.Length)
            {
                // Decode next Unicode code point (handles surrogate pairs)
                System.Text.Rune rune = System.Text.Rune.GetRuneAt(paragraph, index);
                uint codePoint = (uint)rune.Value;
                codePointCount++;

                // Obtain glyph id via the font's encoding
                GlyphId gid = font.Encoding.UnicodeToGid(codePoint);

                string glyphIdString;
                if (gid == null)
                {
                    glyphIdString = "null";
                }
                else
                {
                    // Convert to numeric identifier; for integer ids use ToGlyphUInt32Id()
                    var uintId = gid.ToGlyphUInt32Id();
                    glyphIdString = uintId?.Value.ToString() ?? "null";
                }

                var entry = new Dictionary<string, string>
                {
                    { "unicode", $"U+{codePoint:X4}" },
                    { "glyphId", glyphIdString }
                };
                mappings.Add(entry);

                index += rune.Utf16SequenceLength;
            }

            // Serialize to JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(mappings, jsonOptions);
            File.WriteAllText(outputPath, json, Encoding.UTF8);

            // Summary output
            Console.WriteLine($"Processed {codePointCount} Unicode code points from paragraph.");
            Console.WriteLine($"Mapping saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
