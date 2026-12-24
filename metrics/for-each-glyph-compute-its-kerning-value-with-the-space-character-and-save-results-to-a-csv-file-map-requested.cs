using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/kerning.csv";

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
            var fontDef = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get glyph id for space character
            GlyphId spaceGlyphId = font.Encoding.UnicodeToGid(' ');
            if (spaceGlyphId == null)
            {
                Console.Error.WriteLine("Space glyph not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph ids
            GlyphId[] allGlyphIds = font.GetAllGlyphIds();

            // Prepare CSV content
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("GlyphId,KerningWithSpace");
                foreach (GlyphId gid in allGlyphIds)
                {
                    double kerning = font.Metrics.GetKerningValue(gid, spaceGlyphId);
                    // Retain zero or negative values as requested
                    writer.WriteLine($"{gid},{kerning}");
                }
            }

            // Summary output
            Console.WriteLine($"Processed {allGlyphIds.Length} glyphs. Kerning data saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
