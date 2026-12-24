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
            string outputPath = "output/GlyphCountReportType1.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font (used for reporting glyph count)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Gather required data
            string fontName = font.FontName ?? "Unnamed";
            int glyphCount = font.NumGlyphs;

            // Write CSV report
            using (var writer = new StreamWriter(outputPath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("FontName,GlyphCount");
                writer.WriteLine($"{EscapeCsv(fontName)},{glyphCount}");
            }

            // Summary output
            Console.WriteLine($"Processed font: {fontName}, glyphs: {glyphCount}, report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    // Simple CSV escaping for values containing commas or quotes
    private static string EscapeCsv(string value)
    {
        if (value.Contains("\"") || value.Contains(",") || value.Contains("\n") || value.Contains("\r"))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}
