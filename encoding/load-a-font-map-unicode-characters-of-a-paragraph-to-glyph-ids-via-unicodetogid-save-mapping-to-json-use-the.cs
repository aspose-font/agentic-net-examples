using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;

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
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Paragraph to map (hard‑coded)
            string paragraph = "Hello, world! Привет мир 🌍";

            // Prepare mapping list
            var mappings = new List<object>();

            foreach (var rune in paragraph.EnumerateRunes())
            {
                uint codePoint = (uint)rune.Value;
                GlyphId gid = font.Encoding.UnicodeToGid(codePoint);
                uint? gidValue = null;
                if (gid != null)
                {
                    var uintId = gid.ToGlyphUInt32Id();
                    if (uintId != null)
                    {
                        gidValue = uintId.Value;
                    }
                }

                mappings.Add(new
                {
                    character = rune.ToString(),
                    codePoint = codePoint,
                    glyphId = gidValue
                });
            }

            // Serialize to JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(mappings, jsonOptions);
            File.WriteAllText(outputPath, json);

            // Summary
            Console.WriteLine($"{paragraph.Length} characters processed. Mapping saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
