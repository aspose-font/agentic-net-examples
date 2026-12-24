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
            string inputPath = "samples/Montserrat-Regular.woff";
            string outputPath = "output/subset_woff.ttf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var fontDef = new FontDefinition(FontType.TTF, "woff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Opened font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var merger = HelpersFactory.GetFontCharactersMerger(ttfFont, ttfFont);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            string characters = "ABC123";
            GlyphId[] primaryGlyphs = ttfFont.GetGlyphsForText(characters) ?? Array.Empty<GlyphId>();
            GlyphId[] secondaryGlyphs = Array.Empty<GlyphId>();
            string newFontName = "SubsetFont";

            Font subsetFont = merger.MergeFonts(primaryGlyphs, secondaryGlyphs, newFontName);
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            subsetFont.Save(outputPath);

            Console.WriteLine($"Subset created: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
