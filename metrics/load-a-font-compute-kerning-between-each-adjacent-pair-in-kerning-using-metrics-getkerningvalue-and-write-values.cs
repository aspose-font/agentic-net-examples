using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/kerning.txt";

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
            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to analyze kerning for
            string text = "Kerning";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null || glyphIds.Length < 2)
            {
                Console.Error.WriteLine("Insufficient glyphs for kerning analysis.");
                Environment.ExitCode = 1;
                return;
            }

            var lines = new List<string>();
            for (int i = 0; i < glyphIds.Length - 1; i++)
            {
                GlyphId prevId = glyphIds[i];
                GlyphId nextId = glyphIds[i + 1];

                // Verify glyphs exist
                Glyph prevGlyph = font.GlyphAccessor.GetGlyphById(prevId);
                Glyph nextGlyph = font.GlyphAccessor.GetGlyphById(nextId);
                if (prevGlyph == null || nextGlyph == null)
                {
                    lines.Add($"{text[i]}{text[i + 1]}: missing glyph");
                    continue;
                }

                double kerning = font.Metrics.GetKerningValue(prevId, nextId);
                lines.Add($"{text[i]}{text[i + 1]}: {kerning}");
            }

            // Write kerning results to file
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Kerning data written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
