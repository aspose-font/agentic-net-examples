using System;
using System.IO;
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
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.woff";
            string outputPath = "output/hello_subset.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the WOFF font (treated as TTF)
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TtfFont if necessary
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Font converted = font.Convert(FontType.TTF);
                ttfFont = converted as TtfFont;
                if (ttfFont == null)
                {
                    Console.Error.WriteLine("Failed to convert font to TTF.");
                    Environment.ExitCode = 1;
                    return;
                }
            }

            // Prepare character codes for "Hello"
            uint[] helloCodes = new uint[] { (uint)'H', (uint)'e', (uint)'l', (uint)'o' };
            // Ensure uniqueness (optional)
            helloCodes = System.Linq.Enumerable.Distinct(helloCodes).ToArray();

            // Create merger and generate subset font
            var merger = HelpersFactory.GetFontCharactersMerger(ttfFont, ttfFont);
            TtfFont subsetFont = merger.MergeFonts(helloCodes, new uint[0], "HelloSubset");
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save subset as TTF
            using (FileStream outStream = File.Create(outputPath))
            {
                subsetFont.SaveToFormat(outStream, FontSavingFormats.TTF);
            }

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
