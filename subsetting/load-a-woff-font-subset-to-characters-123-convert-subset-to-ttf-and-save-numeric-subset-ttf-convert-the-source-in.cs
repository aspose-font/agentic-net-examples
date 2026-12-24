using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.woff";
            string outputPath = "output/numeric_subset.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load primary WOFF font as TTF (Aspose.Font treats WOFF as TTF)
            var primaryDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
            );
            Font primaryFontBase = Font.Open(primaryDef);
            if (primaryFontBase == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont primaryFont = primaryFontBase as TtfFont;
            if (primaryFont == null)
            {
                // Convert if necessary
                primaryFont = primaryFontBase.Convert(FontType.TTF) as TtfFont;
                if (primaryFont == null)
                {
                    Console.Error.WriteLine("Primary font could not be converted to TTF.");
                    Environment.ExitCode = 1;
                    return;
                }
            }

            // Load secondary font (same file, separate instance)
            var secondaryDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
            );
            Font secondaryFontBase = Font.Open(secondaryDef);
            if (secondaryFontBase == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont secondaryFont = secondaryFontBase as TtfFont;
            if (secondaryFont == null)
            {
                secondaryFont = secondaryFontBase.Convert(FontType.TTF) as TtfFont;
                if (secondaryFont == null)
                {
                    Console.Error.WriteLine("Secondary font could not be converted to TTF.");
                    Environment.ExitCode = 1;
                    return;
                }
            }

            // Prepare character codes for subset ("123")
            uint[] primaryCharCodes = new uint[] { (uint)'1', (uint)'2', (uint)'3' };
            uint[] secondaryCharCodes = new uint[0]; // no secondary characters

            // Create merger and generate subset font
            var merger = HelpersFactory.GetFontCharactersMerger(primaryFont, secondaryFont);
            TtfFont subsetFont = merger.MergeFonts(primaryCharCodes, secondaryCharCodes, "NumericSubset");
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font as TTF
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Subset font created: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs) -> {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
