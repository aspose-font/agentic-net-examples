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

            // Load font bytes
            byte[] fontBytes = File.ReadAllBytes(inputPath);
            ByteContentStreamSource streamSource = new ByteContentStreamSource(fontBytes);

            // Create FontDefinition for CFF font
            FontDefinition fd = new FontDefinition(FontType.CFF, "cff", streamSource);

            // Open the font
            Font font = Font.Open(fd);

            // Prepare glyph IDs for selected character pairs
            var pairs = new (char first, char second)[]
            {
                ('A', 'V'),
                ('A', 'W'),
                ('T', 'o'),
                ('L', 'y'),
                ('F', 'i')
            };

            // Get all available glyph IDs for existence check
            GlyphId[] allGlyphIds = font.GetAllGlyphIds();

            // Helper to check presence
            bool GlyphExists(GlyphId gid) => Array.Exists(allGlyphIds, g => g.Equals(gid));

            // Build CSV content
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Pair,KerningValue");
                foreach (var (first, second) in pairs)
                {
                    GlyphId gid1 = font.Encoding.UnicodeToGid(first);
                    GlyphId gid2 = font.Encoding.UnicodeToGid(second);

                    // If either glyph is missing, treat kerning as zero and continue
                    double kerning = 0.0;
                    if (GlyphExists(gid1) && GlyphExists(gid2))
                    {
                        kerning = font.Metrics.GetKerningValue(gid1, gid2);
                    }

                    string pair = $"{first}{second}";
                    writer.WriteLine($"{pair},{kerning}");
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - kerning data saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
