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
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/leftsidebearing.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the font using the correct CFF loading pattern
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] allGlyphIds = font.GetAllGlyphIds();
            if (allGlyphIds == null || allGlyphIds.Length == 0)
            {
                Console.Error.WriteLine("No glyphs found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Use the first glyph for demonstration
            GlyphId glyphId = allGlyphIds[0];
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph not found for ID: {glyphId}");
                Environment.ExitCode = 1;
                return;
            }

            // Read LeftSidebearingY
            double leftSideBearingY = glyph.LeftSidebearingY;

            // Write CSV
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("GlyphId,LeftSidebearingY");
                writer.WriteLine($"{glyphId},{leftSideBearingY}");
            }

            // Summary
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs), Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
