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
            string outputPath = "output/glyph_M_metrics.txt";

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
            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get GlyphId for character 'M'
            GlyphId glyphId = font.Encoding.UnicodeToGid('M');
            if (glyphId == null)
            {
                Console.Error.WriteLine("Glyph 'M' not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine("Unable to retrieve glyph 'M' from the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract metric values
            double widthVectorX = glyph.WidthVectorX;
            double leftSidebearingX = glyph.LeftSidebearingX;
            double widthVectorY = glyph.WidthVectorY;
            double leftSidebearingY = glyph.LeftSidebearingY;

            // Write metrics to output file
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Glyph: M");
                writer.WriteLine($"WidthVectorX: {widthVectorX}");
                writer.WriteLine($"LeftSidebearingX: {leftSidebearingX}");
                writer.WriteLine($"WidthVectorY: {widthVectorY}");
                writer.WriteLine($"LeftSidebearingY: {leftSidebearingY}");
            }

            // Summary output
            Console.WriteLine($"Extracted metrics for glyph 'M' from {font.FontName} and saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
