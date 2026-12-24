using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        // Hardcoded paths
        string inputPath = "samples/Montserrat-Regular.woff";
        string outputPath = "output/abc_subset.svg";

        // Verify input file exists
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
            // Load the WOFF font (treated as TTF with woff extension)
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont for helper usage
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get glyph IDs for characters "ABC"
            GlyphId[] primaryGlyphs = font.GetGlyphsForText("ABC");
            if (primaryGlyphs == null)
                primaryGlyphs = Array.Empty<GlyphId>();

            GlyphId[] secondaryGlyphs = Array.Empty<GlyphId>();

            // Create a characters merger
            var merger = HelpersFactory.GetFontCharactersMerger(ttfFont, ttfFont);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Subset to characters "ABC" and give the new font a name
            Font subsetFont = merger.MergeFonts(primaryGlyphs, secondaryGlyphs, "ABCSubset");
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset as SVG
            using (FileStream outStream = File.Create(outputPath))
            {
                subsetFont.SaveToFormat(outStream, FontSavingFormats.SVG);
            }

            // Summary output
            Console.WriteLine($"Subset font '{subsetFont.FontName}' with {subsetFont.NumGlyphs} glyphs saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
