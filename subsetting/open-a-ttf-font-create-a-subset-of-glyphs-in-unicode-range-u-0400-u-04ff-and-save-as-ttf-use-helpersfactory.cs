using System;
using System.IO;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string secondaryPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/subset.ttf";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            if (!File.Exists(secondaryPath))
            {
                Console.Error.WriteLine($"File not found: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load primary TTF font
            var primaryDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font primaryFont = Font.Open(primaryDef);
            if (primaryFont == null)
            {
                Console.Error.WriteLine($"Failed to open primary font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }
            var primaryTtf = primaryFont as TtfFont;
            if (primaryTtf == null)
            {
                Console.Error.WriteLine($"Primary font is not a TrueType font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (different font to avoid duplicate Unicode codes)
            var secondaryDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(secondaryPath)));
            Font secondaryFont = Font.Open(secondaryDef);
            if (secondaryFont == null)
            {
                Console.Error.WriteLine($"Failed to open secondary font: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }
            // Convert secondary font to TTF if necessary
            Font secondaryTtfFont = secondaryFont.Encoding != null ? secondaryFont : secondaryFont.Convert(FontType.TTF);
            var secondaryTtf = secondaryTtfFont as TtfFont;
            if (secondaryTtf == null)
            {
                Console.Error.WriteLine($"Secondary font could not be converted to TrueType: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Build array of Unicode code points for Cyrillic block U+0400..U+04FF
            uint[] cyrillicCodes = Enumerable.Range(0x0400, 0x04FF - 0x0400 + 1)
                                            .Select(cp => (uint)cp)
                                            .ToArray();

            // Empty secondary character set
            uint[] emptyCodes = Array.Empty<uint>();

            // Create merger and produce subset font
            var merger = HelpersFactory.GetFontCharactersMerger(primaryTtf, secondaryTtf);
            TtfFont subsetFont = merger.MergeFonts(cyrillicCodes, emptyCodes, "MontserratSubset");

            // Save the subset font
            subsetFont.Save(outputPath);

            Console.WriteLine($"Created subset font: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
