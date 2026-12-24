using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Input fonts (hard‑coded)
            string primaryPath = "samples/Montserrat-Regular.cff";
            string secondaryPath = "samples/SourceCodePro-Regular.otf";

            // Verify primary font exists
            if (!File.Exists(primaryPath))
            {
                Console.Error.WriteLine($"File not found: {primaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Verify secondary font exists
            if (!File.Exists(secondaryPath))
            {
                Console.Error.WriteLine($"File not found: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load primary CFF font (not a genuine Type‑1, but used for demonstration)
            var primaryDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(primaryPath));
            Font primaryFont = Font.Open(primaryDef);
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Failed to open the primary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert primary font to TTF
            Font primaryConverted = primaryFont.Convert(FontType.TTF);
            if (primaryConverted == null)
            {
                Console.Error.WriteLine("Failed to convert the primary font to TTF.");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont primaryTtf = primaryConverted as TtfFont;
            if (primaryTtf == null)
            {
                Console.Error.WriteLine("Converted primary font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary OTF font
            var secondaryDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(secondaryPath));
            Font secondaryFont = Font.Open(secondaryDef);
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Failed to open the secondary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert secondary font to TTF
            Font secondaryConverted = secondaryFont.Convert(FontType.TTF);
            if (secondaryConverted == null)
            {
                Console.Error.WriteLine("Failed to convert the secondary font to TTF.");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont secondaryTtf = secondaryConverted as TtfFont;
            if (secondaryTtf == null)
            {
                Console.Error.WriteLine("Converted secondary font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get glyph IDs for the text "World" from the primary font
            GlyphId[] primaryGlyphIds = primaryTtf.GetGlyphsForText("World") ?? Array.Empty<GlyphId>();

            // No glyphs from secondary font
            GlyphId[] secondaryGlyphIds = Array.Empty<GlyphId>();

            // Create merger
            var merger = HelpersFactory.GetFontCharactersMerger(primaryTtf, secondaryTtf);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain a font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Merge/subset fonts
            Font mergedFont = merger.MergeFonts(primaryGlyphIds, secondaryGlyphIds, "WorldSubset");
            if (mergedFont == null)
            {
                Console.Error.WriteLine("Font merging failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save result
            string outputPath = "output/world_subset.ttf";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            mergedFont.Save(outputPath);

            // Summary
            Console.WriteLine($"Subset font saved: {outputPath}");
            Console.WriteLine($"Font name: {mergedFont.FontName}");
            Console.WriteLine($"Glyph count: {mergedFont.NumGlyphs}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
