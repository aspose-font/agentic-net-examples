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
            // Input CFF font (used as source for conversion to TTF)
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Output subset TTF font
            string outputPath = "output/example_subset.ttf";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font cffFont = Font.Open(fontDef);
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to open the CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TTF
            Font converted = cffFont.Convert(FontType.TTF);
            TtfFont ttfFont = converted as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Get glyph IDs for the characters "Example"
            GlyphId[] primaryGlyphs = ttfFont.GetGlyphsForText("Example");
            if (primaryGlyphs == null)
                primaryGlyphs = Array.Empty<GlyphId>();

            // No secondary glyphs
            GlyphId[] secondaryGlyphs = Array.Empty<GlyphId>();

            // Create merger and produce subset font
            var merger = HelpersFactory.GetFontCharactersMerger(ttfFont, ttfFont);
            Font mergedFont = merger.MergeFonts(primaryGlyphs, secondaryGlyphs, "ExampleSubset");
            TtfFont subsetFont = mergedFont as TtfFont;
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Merging fonts failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font
            subsetFont.Save(outputPath);

            // Summary
            Console.WriteLine($"Created subset font '{subsetFont.FontName}' with {subsetFont.NumGlyphs} glyphs at {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
