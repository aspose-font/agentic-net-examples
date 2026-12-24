using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/closepath_count.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using the correct FontType and file extension
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph IDs
            GlyphId[] allGlyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            if (allGlyphIds.Length == 0)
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
                Console.Error.WriteLine($"Glyph not found for ID {glyphId}.");
                Environment.ExitCode = 1;
                return;
            }

            // Count ClosePath segments in the glyph's path
            int closePathCount = 0;
            if (!glyph.IsEmpty && glyph.Path != null && glyph.Path.Segments != null)
            {
                foreach (var segment in glyph.Path.Segments)
                {
                    if (segment is ClosePath)
                        closePathCount++;
                }
            }

            // Write the count to the output text file
            File.WriteAllText(outputPath, closePathCount.ToString());

            // Summary output
            Console.WriteLine($"Font: {font.FontName}, GlyphId: {glyphId}, ClosePath count: {closePathCount}, saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
