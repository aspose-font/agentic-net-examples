using System;
using System.IO;
using System.Text;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/SubsetArabic.ttf";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font (primary)
            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font primaryFont = Font.Open(fontDef);
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }

            var primaryTtf = primaryFont as TtfFont;
            if (primaryTtf == null)
            {
                Console.Error.WriteLine("Primary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load the same font again for the secondary instance (required by merger)
            Font secondaryFont = Font.Open(fontDef);
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }

            var secondaryTtf = secondaryFont as TtfFont;
            if (secondaryTtf == null)
            {
                Console.Error.WriteLine("Secondary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Build a string containing all characters in the Arabic block (U+0600‑U+06FF)
            var sb = new StringBuilder();
            for (int cp = 0x0600; cp <= 0x06FF; cp++)
                sb.Append(char.ConvertFromUtf32(cp));
            string arabicChars = sb.ToString();

            // Get glyph IDs for characters that actually exist in the font, excluding .notdef (id 0)
            GlyphId[] allGlyphs = primaryTtf.GetGlyphsForText(arabicChars) ?? Array.Empty<GlyphId>();
            GlyphId[] primaryGlyphs = allGlyphs
                .Where(g => primaryTtf.Encoding != null && primaryTtf.Encoding.GidToUnicode(g) != 0)
                .ToArray();

            // Prepare merger (secondary selection is empty)
            var merger = HelpersFactory.GetFontCharactersMerger(primaryTtf, secondaryTtf);
            GlyphId[] emptyGlyphs = Array.Empty<GlyphId>();
            TtfFont subsetFont = merger.MergeFonts(primaryGlyphs, emptyGlyphs, "SubsetArabic");

            // Save the subset font
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Created subset font \"{subsetFont.FontName}\" with {subsetFont.NumGlyphs} glyphs at {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
