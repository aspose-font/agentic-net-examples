using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/ratio.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font (treated as Type1 metrics)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve metrics
            var metrics = font.Metrics;
            double ascender = metrics.Ascender;
            uint unitsPerEm = metrics.UnitsPerEM;
            double ratio = ascender / unitsPerEm;

            // Write result to file
            File.WriteAllText(outputPath, ratio.ToString("F4"));

            // Handle missing glyphs: attempt to get a glyph for a character that may be absent
            string testChar = "Ω";
            GlyphId[] glyphIds = font.GetGlyphsForText(testChar);
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.WriteLine($"Glyph for character '{testChar}' not found.");
            }
            else
            {
                GlyphId gid = glyphIds[0];
                uint unicode = font.Encoding.GidToUnicode(gid);
                Console.WriteLine($"Glyph ID for '{testChar}': {gid}, Unicode: U+{unicode:X4}");
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName}");
            Console.WriteLine($"Ascender: {ascender}");
            Console.WriteLine($"UnitsPerEM: {unitsPerEm}");
            Console.WriteLine($"Line height ratio (Ascender/UnitsPerEM): {ratio:F4}");
            Console.WriteLine($"Result saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
