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
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/subset-punct.ttf";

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
            var fd1 = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font1 = Font.Open(fd1);
            if (font1 == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }
            var ttfFont1 = font1 as TtfFont;
            if (ttfFont1 == null)
            {
                Console.Error.WriteLine($"Font is not a TrueType font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the secondary font (same file, separate instance)
            var fd2 = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font2 = Font.Open(fd2);
            if (font2 == null)
            {
                Console.Error.WriteLine($"Failed to open secondary font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }
            var ttfFont2 = font2 as TtfFont;
            if (ttfFont2 == null)
            {
                Console.Error.WriteLine($"Secondary font is not a TrueType font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Define punctuation characters to keep
            string punctuation = "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";

            // Get glyph IDs for the punctuation characters
            GlyphId[] primaryGlyphs = ttfFont1.GetGlyphsForText(punctuation) ?? Array.Empty<GlyphId>();
            GlyphId[] secondaryGlyphs = Array.Empty<GlyphId>(); // empty selection for secondary font

            // Create the merger
            var merger = HelpersFactory.GetFontCharactersMerger(ttfFont1, ttfFont2);

            // Merge fonts to create subset
            TtfFont subsetFont = merger.MergeFonts(primaryGlyphs, secondaryGlyphs, "SubsetPunct");

            // Save the subset font
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Created subset font '{subsetFont.FontName}' with {subsetFont.NumGlyphs} glyphs. Saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
