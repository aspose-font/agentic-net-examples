using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/cmap.json";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont
            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access cmap table
            var cmapTable = ttfFont.TtfTables.CMapTable;
            if (cmapTable == null)
            {
                Console.Error.WriteLine("CMap table not found.");
                Environment.ExitCode = 1;
                return;
            }

            // Find a Unicode sub‑table
            var unicodeSubTable = cmapTable.FindUnicodeTable();
            if (unicodeSubTable == null)
            {
                Console.Error.WriteLine("No Unicode cmap sub‑table found.");
                Environment.ExitCode = 1;
                return;
            }

            // Collect Unicode → GlyphId mapping
            var mapping = new Dictionary<string, string>();

            var codes = unicodeSubTable.GetAllCodes();
            if (codes != null)
            {
                foreach (uint code in codes)
                {
                    string unicodeKey = $"U+{code:X4}";
                    string text = char.ConvertFromUtf32((int)code);
                    GlyphId[] glyphIds = ttfFont.GetGlyphsForText(text);
                    if (glyphIds != null && glyphIds.Length > 0)
                    {
                        mapping[unicodeKey] = glyphIds[0].ToString();
                    }
                }
            }

            // Serialize mapping to JSON
            var json = JsonSerializer.Serialize(mapping, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) – mapping saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
