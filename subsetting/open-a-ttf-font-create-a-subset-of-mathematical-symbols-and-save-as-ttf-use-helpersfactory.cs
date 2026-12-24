using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/Montserrat-MathSubset.ttf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Load primary font
            var primaryDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font primaryFontBase = Font.Open(primaryDef);
            if (primaryFontBase == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }
            var primaryFont = primaryFontBase as TtfFont;
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Primary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (distinct instance)
            Font secondaryFontBase = Font.Open(primaryDef);
            if (secondaryFontBase == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }
            var secondaryFont = secondaryFontBase as TtfFont;
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Secondary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Define mathematical symbols to keep
            string mathChars = "∑∞√≈≤≥";

            // Get glyph IDs for the characters from the primary font
            GlyphId[] allGlyphs = primaryFont.GetGlyphsForText(mathChars);
            var primaryGlyphs = new List<GlyphId>();
            foreach (var gid in allGlyphs)
            {
                if (gid != null)
                    primaryGlyphs.Add(gid);
            }

            if (primaryGlyphs.Count == 0)
            {
                Console.Error.WriteLine("No glyphs found for the specified characters.");
                Environment.ExitCode = 1;
                return;
            }

            // Empty secondary selection
            GlyphId[] secondaryGlyphs = Array.Empty<GlyphId>();

            // Create merger
            var merger = HelpersFactory.GetFontCharactersMerger(primaryFont, secondaryFont);

            // Merge fonts using GlyphId overload
            TtfFont subsetFont = merger.MergeFonts(primaryGlyphs.ToArray(), secondaryGlyphs, "MontserratMathSubset");

            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save the subset font as TTF
            subsetFont.Save(outputPath);

            // Summary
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
