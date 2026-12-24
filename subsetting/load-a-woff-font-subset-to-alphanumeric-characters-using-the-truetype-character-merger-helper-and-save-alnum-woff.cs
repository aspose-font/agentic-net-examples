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
        const string inputPath = "samples/Montserrat-Regular.woff";
        const string outputPath = "output/alnum_woff.ttf";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load the WOFF font as a TrueType font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            const string alnumChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            // Get glyph IDs for the alphanumeric characters
            GlyphId[] primaryGlyphs = ttfFont.GetGlyphsForText(alnumChars);
            if (primaryGlyphs == null)
            {
                primaryGlyphs = Array.Empty<GlyphId>();
            }

            // Obtain the characters merger helper
            var merger = HelpersFactory.GetFontCharactersMerger(ttfFont, ttfFont);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain the font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Perform subsetting
            Font subsetFont = merger.MergeFonts(primaryGlyphs, Array.Empty<GlyphId>(), "AlnumSubset");
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Subsetting failed; resulting font is null.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font as TTF
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Original font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Subset font: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Saved subset to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
