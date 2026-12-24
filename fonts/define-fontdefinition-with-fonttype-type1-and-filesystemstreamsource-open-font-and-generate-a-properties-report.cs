using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/font_report.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create FontDefinition for a CFF font (as the available sample)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));

            // Open the font
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Gather font properties
            string fontName = font.FontName ?? "N/A";
            string fontFamily = font.FontFamily ?? "N/A";
            int glyphCount = font.NumGlyphs;
            string fontStyle = font.Style ?? "N/A";
            string fontType = font.FontType.ToString();

            // Write report
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Font Name   : {fontName}");
                writer.WriteLine($"Font Family : {fontFamily}");
                writer.WriteLine($"Font Style  : {fontStyle}");
                writer.WriteLine($"Font Type   : {fontType}");
                writer.WriteLine($"Glyph Count : {glyphCount}");
            }

            // Summary output
            Console.WriteLine($"Processed font \"{fontName}\" ({glyphCount} glyphs). Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
