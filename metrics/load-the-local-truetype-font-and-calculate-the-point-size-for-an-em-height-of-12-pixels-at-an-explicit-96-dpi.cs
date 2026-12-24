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
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/report.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Calculate point size for 12‑pixel EM height at 96 DPI
            double pixels = 12.0;
            double dpi = 96.0;
            double pointSize = pixels * 72.0 / dpi; // 9 points

            // Gather basic font information
            string fontName = font.FontName ?? "Unnamed";
            int glyphCount = font.NumGlyphs;

            // Handle missing glyphs by iterating and skipping nulls
            GlyphId[] allGlyphIds = font.GetAllGlyphIds();
            int validGlyphs = 0;
            foreach (var gid in allGlyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph != null)
                {
                    validGlyphs++;
                }
            }

            // Write report
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Font Name: {fontName}");
                writer.WriteLine($"Total Glyphs Declared: {glyphCount}");
                writer.WriteLine($"Valid Glyph Objects Found: {validGlyphs}");
                writer.WriteLine($"EM Height (pixels): {pixels}");
                writer.WriteLine($"DPI: {dpi}");
                writer.WriteLine($"Calculated Point Size: {pointSize:F2} pt");
            }

            // Summary output
            Console.WriteLine($"Processed font \"{fontName}\" ({validGlyphs}/{glyphCount} glyphs valid).");
            Console.WriteLine($"Calculated point size: {pointSize:F2} pt.");
            Console.WriteLine($"Report saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
