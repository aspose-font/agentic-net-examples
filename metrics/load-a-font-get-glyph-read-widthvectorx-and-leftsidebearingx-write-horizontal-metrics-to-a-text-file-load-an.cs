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
        string outputPath = "output/horizontal_metrics.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            // Load the font using FontDefinition
            var fontDef = new FontDefinition(
                FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] allGlyphIds = font.GetAllGlyphIds();
            int processedCount = 0;

            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Font: {font.FontName}");
                writer.WriteLine($"Total Glyphs: {allGlyphIds.Length}");
                writer.WriteLine("GlyphId\tWidthVectorX\tLeftSidebearingX");
                foreach (var gid in allGlyphIds)
                {
                    // Retrieve glyph; handle possible null (missing glyph)
                    Glyph glyph = font.GetGlyphById(gid);
                    if (glyph == null)
                    {
                        // Skip missing glyphs
                        continue;
                    }

                    // Project required metrics
                    double widthX = glyph.WidthVectorX;
                    double leftSideX = glyph.LeftSidebearingX;

                    writer.WriteLine($"{gid}\t{widthX}\t{leftSideX}");
                    processedCount++;
                }

                // Example of handling a specific character that may be missing
                string testChar = "Ω"; // Greek capital omega
                GlyphId[] idsForChar = font.GetGlyphsForText(testChar);
                if (idsForChar.Length == 0)
                {
                    writer.WriteLine($"Character '{testChar}' not present in the font.");
                }
                else
                {
                    foreach (var gid in idsForChar)
                    {
                        Glyph glyph = font.GetGlyphById(gid);
                        if (glyph != null)
                        {
                            double widthX = glyph.WidthVectorX;
                            double leftSideX = glyph.LeftSidebearingX;
                            writer.WriteLine($"Char '{testChar}' GlyphId {gid}: WidthVectorX={widthX}, LeftSidebearingX={leftSideX}");
                        }
                    }
                }
            }

            // Summary output
            Console.WriteLine($"Processed {processedCount} glyphs from '{font.FontName}'. Metrics written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
