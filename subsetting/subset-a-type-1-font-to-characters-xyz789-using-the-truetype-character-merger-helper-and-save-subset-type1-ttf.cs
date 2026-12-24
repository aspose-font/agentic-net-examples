using System;
using System.IO;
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
            // Input CFF font (used as source)
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the CFF font
            var cffDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font cffFont = Font.Open(cffDef);
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to open the source font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TtfFont) in memory
            Font converted = cffFont.Convert(FontType.TTF);
            TtfFont ttfFont = converted as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Create a characters merger helper
            var merger = HelpersFactory.GetFontCharactersMerger(ttfFont, ttfFont);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain a font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Subset to the characters "xyz789"
            string charactersToKeep = "xyz789";
            GlyphId[] primaryGlyphs = ttfFont.GetGlyphsForText(charactersToKeep) ?? Array.Empty<GlyphId>();
            GlyphId[] secondaryGlyphs = Array.Empty<GlyphId>();
            string newFontName = "SubsetFont";

            Font subsetFont = merger.MergeFonts(primaryGlyphs, secondaryGlyphs, newFontName);
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Font subsetting failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset as a TrueType file
            string outputPath = "output/subset_type1.ttf";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
            subsetFont.Save(outputPath);

            // Summary
            Console.WriteLine($"Subset created: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
