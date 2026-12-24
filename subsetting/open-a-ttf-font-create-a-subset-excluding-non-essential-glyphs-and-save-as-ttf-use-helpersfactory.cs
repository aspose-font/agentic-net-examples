using System;
using System.IO;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths (hard‑coded)
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/MontserratSubset.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the primary font
            var primaryDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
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

            // Load a second instance of the same font (required by merger)
            var secondaryDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font secondaryFontBase = Font.Open(secondaryDef);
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

            // Characters to keep in the subset
            string keepChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            uint[] primaryCodes = keepChars.Select(c => (uint)c).ToArray();
            uint[] secondaryCodes = new uint[0]; // empty secondary selection

            // Create the merger
            var merger = HelpersFactory.GetFontCharactersMerger(primaryFont, secondaryFont);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Merge to create subset font
            TtfFont subsetFont = merger.MergeFonts(primaryCodes, secondaryCodes, "MontserratSubset");
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Font subsetting failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Subset font saved: {outputPath}");
            Console.WriteLine($"Font name: {subsetFont.FontName}");
            Console.WriteLine($"Glyph count: {subsetFont.NumGlyphs}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
