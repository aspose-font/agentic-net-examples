using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Cff;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/kerning.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the CFF font using FileInfo
            var fileInfo = new FileInfo(inputPath);
            var fontFileDef = new FontFileDefinition(fileInfo);
            var fontDef = new FontDefinition(FontType.CFF, fontFileDef);
            Font font = Font.Open(fontDef);

            // Prepare character pairs for kerning extraction
            var pairs = new (char first, char second)[]
            {
                ('A', 'V'),
                ('T', 'o'),
                ('W', 'A')
            };

            // Write CSV header
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Pair,Kerning");

                foreach (var (first, second) in pairs)
                {
                    // Map characters to glyph IDs
                    GlyphId gid1 = font.Encoding.UnicodeToGid(first);
                    GlyphId gid2 = font.Encoding.UnicodeToGid(second);

                    // Retrieve kerning value (preserve zero or negative values)
                    double kerning = font.Metrics.GetKerningValue(gid1, gid2);

                    // Write result
                    string pairLabel = $"{first}-{second}";
                    writer.WriteLine($"{pairLabel},{kerning}");
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) kerning data saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
