using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        // Hardcoded paths
        string inputPath = "samples/Montserrat-Regular.ttf";
        string outputPath = "output/MetricsTrueType.txt";

        // Input file existence check
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load the TrueType font using FontFileDefinition and FontDefinition
            var fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));
            var fontDef = new FontDefinition(FontType.TTF, fileDef);
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract basic metrics
            var metrics = font.Metrics;

            // Sample text to demonstrate glyph handling
            string sampleText = "Hello, 世界";
            GlyphId[] glyphIds = font.GetGlyphsForText(sampleText);

            // Write report
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Font Name: {font.FontName}");
                writer.WriteLine($"Number of Glyphs: {font.NumGlyphs}");
                writer.WriteLine("Metrics:");
                writer.WriteLine($"  Ascender: {metrics.Ascender}");
                writer.WriteLine($"  Descender: {metrics.Descender}");
                writer.WriteLine($"  TypoAscender: {metrics.TypoAscender}");
                writer.WriteLine($"  TypoDescender: {metrics.TypoDescender}");
                writer.WriteLine($"  UnitsPerEM: {metrics.UnitsPerEM}");
                writer.WriteLine();

                writer.WriteLine($"Sample Text: \"{sampleText}\"");
                if (glyphIds != null && glyphIds.Length > 0)
                {
                    writer.WriteLine("Glyph Mapping (character -> GlyphId, Unicode):");
                    for (int i = 0; i < glyphIds.Length; i++)
                    {
                        GlyphId gid = glyphIds[i];
                        uint unicode = font.Encoding.GidToUnicode(gid);
                        string unicodeStr = unicode != 0 ? $"U+{unicode:X4}" : "missing";
                        uint glyphIdValue = gid.ToGlyphUInt32Id().Value;
                        writer.WriteLine($"  '{sampleText[i]}' -> GlyphId {glyphIdValue}, Unicode {unicodeStr}");
                    }
                }
                else
                {
                    writer.WriteLine("No glyphs could be retrieved for the sample text.");
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) – metrics written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
