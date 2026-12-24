using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            // Default input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/currency-subset.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the source TrueType font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font baseFont = Font.Open(fontDef);
            if (baseFont == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont for merging utilities
            TtfFont sourceFont = baseFont as TtfFont;
            if (sourceFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Define currency symbols to keep
            string currencyChars = "$€£¥₽";
            GlyphId[] primaryGlyphs = sourceFont.GetGlyphsForText(currencyChars);
            if (primaryGlyphs == null)
                primaryGlyphs = Array.Empty<GlyphId>();

            // Identify missing characters (optional logging)
            // Build a set of characters that were not mapped
            var missing = new System.Collections.Generic.List<char>();
            foreach (char ch in currencyChars)
            {
                uint code = ch;
                GlyphId[] gidArr = sourceFont.GetGlyphsForText(ch.ToString());
                if (gidArr == null || gidArr.Length == 0)
                    missing.Add(ch);
            }
            if (missing.Count > 0)
            {
                Console.Error.WriteLine("Warning: The following characters were not found in the source font: " + string.Join(", ", missing));
            }

            // Empty secondary selection
            GlyphId[] secondaryGlyphs = Array.Empty<GlyphId>();

            // Create merger and generate subset font
            var merger = HelpersFactory.GetFontCharactersMerger(sourceFont, sourceFont);
            TtfFont subsetFont = merger.MergeFonts(primaryGlyphs, secondaryGlyphs, "CurrencySubset");

            // Save the subset font
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Subset font created: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
