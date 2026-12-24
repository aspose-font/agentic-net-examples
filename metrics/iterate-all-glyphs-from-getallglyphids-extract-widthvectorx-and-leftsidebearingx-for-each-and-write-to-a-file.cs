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
            string outputPath = "output/glyph_metrics.txt";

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
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds();

            // Write metrics to output file
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("GlyphId\tWidthVectorX\tLeftSidebearingX");
                foreach (GlyphId gid in glyphIds)
                {
                    Glyph glyph = font.GetGlyphById(gid);
                    if (glyph == null)
                        continue; // Skip missing glyphs

                    double width = glyph.WidthVectorX;
                    double leftSide = glyph.LeftSidebearingX;
                    uint numericId = gid.ToGlyphUInt32Id().Value;

                    writer.WriteLine($"{numericId}\t{width}\t{leftSide}");
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed.");
            Console.WriteLine($"Metrics written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
