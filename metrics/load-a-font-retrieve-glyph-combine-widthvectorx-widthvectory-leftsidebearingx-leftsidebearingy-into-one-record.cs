using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/glyphs.csv";

            // Input file existence check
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

            // Retrieve all glyph IDs
            GlyphId[] allGlyphIds = font.GetAllGlyphIds();
            if (allGlyphIds == null || allGlyphIds.Length == 0)
            {
                Console.Error.WriteLine("No glyphs found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare CSV content
            var sb = new StringBuilder();
            sb.AppendLine("GlyphId,WidthVectorX,WidthVectorY,LeftSidebearingX,LeftSidebearingY");

            foreach (var gid in allGlyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    // Skip missing glyphs
                    continue;
                }

                // Extract required metrics
                double widthX = glyph.WidthVectorX;
                double widthY = glyph.WidthVectorY;
                double lsbX = glyph.LeftSidebearingX;
                double lsbY = glyph.LeftSidebearingY;

                // Write CSV line
                sb.AppendLine($"{gid},{widthX},{widthY},{lsbX},{lsbY}");
            }

            // Write to file
            File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);

            // Summary output
            Console.WriteLine($"Font: {font.FontName}");
            Console.WriteLine($"Processed glyphs: {allGlyphIds.Length}");
            Console.WriteLine($"CSV saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
