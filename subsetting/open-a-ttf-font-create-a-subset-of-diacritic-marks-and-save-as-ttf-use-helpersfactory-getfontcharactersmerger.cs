using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string primaryPath = "samples/Montserrat-Regular.ttf";
            string secondaryPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/MontserratSubset.ttf";

            // Verify input files exist
            if (!File.Exists(primaryPath))
            {
                Console.Error.WriteLine($"File not found: {primaryPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(secondaryPath))
            {
                Console.Error.WriteLine($"File not found: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load primary TTF font
            var primaryDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(primaryPath));
            Font primaryBase = Font.Open(primaryDef);
            var primaryFont = primaryBase as TtfFont;
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Failed to load primary TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (OTF) and convert to TTF
            var secondaryDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(secondaryPath));
            Font secondaryBase = Font.Open(secondaryDef);
            if (secondaryBase == null)
            {
                Console.Error.WriteLine("Failed to load secondary font.");
                Environment.ExitCode = 1;
                return;
            }
            Font secondaryConverted = secondaryBase.Convert(FontType.TTF);
            var secondaryFont = secondaryConverted as TtfFont;
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Failed to convert secondary font to TTF.");
                Environment.ExitCode = 1;
                return;
            }

            // Define diacritic characters to keep (U+0300 .. U+0304)
            string diacriticText = "\u0300\u0301\u0302\u0303\u0304";
            GlyphId[] primaryGlyphs = primaryFont.GetGlyphsForText(diacriticText) ?? Array.Empty<GlyphId>();
            GlyphId[] secondaryGlyphs = Array.Empty<GlyphId>(); // empty selection for secondary font

            // Create merger and produce subset font
            var merger = HelpersFactory.GetFontCharactersMerger(primaryFont, secondaryFont);
            TtfFont subsetFont = merger.MergeFonts(primaryGlyphs, secondaryGlyphs, "MontserratSubset") as TtfFont;
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font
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
