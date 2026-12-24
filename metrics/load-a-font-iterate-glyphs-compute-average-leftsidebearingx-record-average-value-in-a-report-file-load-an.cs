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

            // Open the font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Iterate glyphs and compute average LeftSidebearingX
            GlyphId[] allGlyphIds = font.GetAllGlyphIds();
            double sumLeftSidebearingX = 0.0;
            int processedCount = 0;

            foreach (GlyphId gid in allGlyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph != null)
                {
                    // Glyph may have LeftSidebearingX property (double/float)
                    sumLeftSidebearingX += glyph.LeftSidebearingX;
                    processedCount++;
                }
            }

            double averageLeftSidebearingX = processedCount > 0 ? sumLeftSidebearingX / processedCount : 0.0;

            // Write report
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Font Name: {font.FontName}");
                writer.WriteLine($"Glyph Count: {font.NumGlyphs}");
                writer.WriteLine($"Processed Glyphs: {processedCount}");
                writer.WriteLine($"Average LeftSidebearingX: {averageLeftSidebearingX:F4}");
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Avg LeftSidebearingX: {averageLeftSidebearingX:F4}");
            Console.WriteLine($"Report saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
