using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/units.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(
                FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
            );
            Font font = Font.Open(fontDef);

            // Retrieve UnitsPerEM from metrics
            uint unitsPerEm = font.Metrics.UnitsPerEM;

            // Write value to CSV
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine("UnitsPerEm");
                writer.WriteLine(unitsPerEm);
            }

            // Example handling of missing glyphs for a sample text
            string sampleText = "Hello, 世界";
            GlyphId[] glyphIds = font.GetGlyphsForText(sampleText);
            int availableGlyphCount = 0;
            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph != null)
                {
                    availableGlyphCount++;
                }
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName}, Total Glyphs: {font.NumGlyphs}, Glyphs found in sample text: {availableGlyphCount}, UnitsPerEm: {unitsPerEm}");
            Console.WriteLine($"CSV saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
