using System;
using System.IO;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/Montserrat-GreekSubset.ttf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Load primary font
            var fd1 = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font1 = Font.Open(fd1);
            if (font1 == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }
            var ttfFont1 = font1 as TtfFont;
            if (ttfFont1 == null)
            {
                Console.Error.WriteLine("Primary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (distinct instance of the same file)
            var fd2 = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font2 = Font.Open(fd2);
            if (font2 == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }
            var ttfFont2 = font2 as TtfFont;
            if (ttfFont2 == null)
            {
                Console.Error.WriteLine("Secondary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Greek Unicode code points (basic Greek block, capitals and small letters)
            uint[] greekCodes = Enumerable.Range(0x0370, 0x03FF - 0x0370 + 1)
                .Select(i => (uint)i)
                .Where(code => (code >= 0x0391 && code <= 0x03A9) || // Capital letters
                               (code >= 0x03B1 && code <= 0x03C9))   // Small letters
                .ToArray();

            // Build a string with the Greek characters
            string greekText = string.Concat(greekCodes.Select(c => char.ConvertFromUtf32((int)c)));

            // Get glyphs that actually exist in the primary font for the Greek text
            GlyphId[] existingGlyphs = ttfFont1.GetGlyphsForText(greekText) ?? Array.Empty<GlyphId>();

            // Convert those glyphs back to Unicode code points, filtering out unmapped ones
            uint[] existingCodes = existingGlyphs
                .Select(gid => ttfFont1.Encoding?.GidToUnicode(gid) ?? 0)
                .Where(code => code != 0)
                .Distinct()
                .ToArray();

            // Create merger
            var merger = HelpersFactory.GetFontCharactersMerger(ttfFont1, ttfFont2);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Merge fonts using the Unicode code point overload (secondary set empty)
            TtfFont subsetFont = merger.MergeFonts(existingCodes, new uint[0], "MontserratGreekSubset");
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Font subsetting failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save subset font as TTF
            subsetFont.Save(outputPath);

            // Summary
            Console.WriteLine($"Created subset font: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
