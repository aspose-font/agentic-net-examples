using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Cff;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/metrics.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Create FontDefinition for CFF font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            CffFont cffFont = font as CffFont;
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to load the font as a CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Basic font info for summary
            string fontName = cffFont.FontName;
            int glyphCount = cffFont.NumGlyphs;

            // Characters to examine
            string characters = "AVW";
            GlyphId[] glyphIds = cffFont.GetGlyphsForText(characters);

            var lines = new List<string>();
            lines.Add("Character,GlyphId,Width");

            // Extract width for each glyph
            for (int i = 0; i < characters.Length; i++)
            {
                char ch = characters[i];
                GlyphId gid = (glyphIds != null && i < glyphIds.Length) ? glyphIds[i] : null;
                if (gid == null)
                    continue; // missing glyph, skip

                double width = ((CffFontMetrics)cffFont.Metrics).GetGlyphWidth(gid);
                lines.Add($"{ch},{gid},{width}");
            }

            // Kerning pairs to query
            var kerningPairs = new (char first, char second)[]
            {
                ('A', 'V'),
                ('A', 'W'),
                ('A', 'A')
            };

            lines.Add("Pair,Kerning");
            foreach (var pair in kerningPairs)
            {
                GlyphId[] firstArr = cffFont.GetGlyphsForText(pair.first.ToString());
                GlyphId[] secondArr = cffFont.GetGlyphsForText(pair.second.ToString());

                GlyphId gidFirst = (firstArr != null && firstArr.Length > 0) ? firstArr[0] : null;
                GlyphId gidSecond = (secondArr != null && secondArr.Length > 0) ? secondArr[0] : null;

                if (gidFirst == null || gidSecond == null)
                {
                    lines.Add($"{pair.first}{pair.second},missing");
                    continue;
                }

                double kerning = cffFont.Metrics.GetKerningValue(gidFirst, gidSecond);
                lines.Add($"{pair.first}{pair.second},{kerning}");
            }

            // Write CSV file
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"Processed font '{fontName}' ({glyphCount} glyphs). Metrics saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
