using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        // Hardcoded paths
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/type1_metrics.csv";

        // Input file existence check
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load the font (CFF format)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);

            // Prepare CSV writer
            using var writer = new StreamWriter(outputPath);
            writer.WriteLine("GlyphId,Unicode,WidthX");

            // Iterate over all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds();
            foreach (var gid in glyphIds)
            {
                // Get Unicode code point (may be 0 if not mapped)
                uint unicode = font.Encoding.GidToUnicode(gid);
                string unicodeStr = unicode != 0 ? ((char)unicode).ToString() : "";

                // Get glyph and its horizontal advance width
                var glyph = font.GetGlyphById(gid);
                double widthX = glyph.WidthVectorX;

                writer.WriteLine($"{gid},{unicodeStr},{widthX}");
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. CSV saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
