using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.TtfTables;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/xheight.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using FontDefinition (explicit extension)
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            // Obtain TtfTables via reflection (since TtfFont type is not exposed directly)
            var ttfTablesProp = font.GetType().GetProperty("TtfTables");
            if (ttfTablesProp == null)
            {
                Console.Error.WriteLine("The loaded font does not expose TtfTables.");
                Environment.ExitCode = 1;
                return;
            }

            var ttfTables = ttfTablesProp.GetValue(font) as TtfTableRepository;
            if (ttfTables == null)
            {
                Console.Error.WriteLine("Failed to retrieve TtfTableRepository from the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access SXHeight from OS/2 table
            short sxHeight = ttfTables.Os2Table.SXHeight;

            // Write CSV header and value
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine("XHeight");
                writer.WriteLine(sxHeight);
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - XHeight: {sxHeight}");
            Console.WriteLine($"CSV written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
