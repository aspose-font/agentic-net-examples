using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/metrics.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using a FontDefinition
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);

            // Retrieve OS/2 table values if available
            short sCapHeight = 0;
            short sXHeight = 0;

            if (font is TtfFont ttfFont)
            {
                var os2Table = ttfFont.TtfTables?.Os2Table;
                if (os2Table != null)
                {
                    sCapHeight = os2Table.SCapHeight;
                    sXHeight = os2Table.SXHeight;
                }
            }

            // Write CSV line: FontName,SCapHeight,SXHeight
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"{font.FontName},{sCapHeight},{sXHeight}");
            }

            // Summary output
            Console.WriteLine($"Processed {font.FontName} ({font.NumGlyphs} glyphs). Metrics saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
