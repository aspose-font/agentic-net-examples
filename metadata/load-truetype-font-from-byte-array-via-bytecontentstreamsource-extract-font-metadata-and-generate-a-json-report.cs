using System;
using System.IO;
using System.Text.Json;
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
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/report.json";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load font from byte array
            byte[] fontData = File.ReadAllBytes(inputPath);
            var byteSource = new ByteContentStreamSource(fontData);
            var fontDef = new FontDefinition(FontType.TTF, "ttf", byteSource);
            Font font = Font.Open(fontDef);

            // Extract metadata
            var report = new
            {
                FontName = font.FontName ?? null,
                FontFamily = font.FontFamily ?? null,
                Style = font.Style ?? null,
                NumGlyphs = font.NumGlyphs,
                PostscriptName = font.PostscriptNames?.ToString() ?? null,
                FontNames = font.FontNames?.ToString() ?? null
            };

            // Serialize to JSON
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs). JSON report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
