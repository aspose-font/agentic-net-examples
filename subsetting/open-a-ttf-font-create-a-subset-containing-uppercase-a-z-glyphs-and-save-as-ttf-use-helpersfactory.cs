using System;
using System.IO;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/subset-AZ.ttf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

        try
        {
            // Load the source font twice to obtain distinct instances
            var fd1 = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            var fd2 = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));

            var sourceFont1 = Font.Open(fd1) as TtfFont;
            var sourceFont2 = Font.Open(fd2) as TtfFont;

            if (sourceFont1 == null || sourceFont2 == null)
            {
                Console.Error.WriteLine("Failed to open the source font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare Unicode code points for uppercase A-Z
            uint[] upperCaseCodes = Enumerable.Range('A', 'Z' - 'A' + 1)
                                              .Select(c => (uint)c)
                                              .ToArray();

            // Empty second selection
            uint[] emptyCodes = Array.Empty<uint>();

            // Get the merger helper
            var merger = HelpersFactory.GetFontCharactersMerger(sourceFont1, sourceFont2);

            // Merge fonts to create subset
            TtfFont subsetFont = merger.MergeFonts(upperCaseCodes, emptyCodes, "Subset-AZ");

            // Save the subset font
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Subset font created: {subsetFont.FontName}");
            Console.WriteLine($"Glyph count: {subsetFont.NumGlyphs}");
            Console.WriteLine($"Saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
