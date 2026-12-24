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
        try
        {
            // Input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/alnum_type1.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font baseFont = Font.Open(fontDef);
            if (baseFont == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF) font
            Font converted = baseFont.Convert(FontType.TTF);
            if (converted == null)
            {
                Console.Error.WriteLine("Failed to convert the font to TTF.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont for the merger helper
            TtfFont ttfFont = converted as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Converted font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare alphanumeric characters
            string alnumChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            // Get glyph IDs for the alphanumeric characters
            GlyphId[] primaryGlyphs = ttfFont.GetGlyphsForText(alnumChars) ?? Array.Empty<GlyphId>();
            GlyphId[] secondaryGlyphs = Array.Empty<GlyphId>();

            // Get the characters merger helper
            var merger = HelpersFactory.GetFontCharactersMerger(ttfFont, ttfFont);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain the font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Merge the selected characters into a new subset font
            Font subsetFont = merger.MergeFonts(primaryGlyphs, secondaryGlyphs, "AlnumSubset");
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create the subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Subset font saved to: {outputPath}");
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
