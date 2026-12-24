using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs; // GlyphId and related types are defined here
using Aspose.Font.TtfHelpers; // HelpersFactory is defined in this namespace

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/fontMetrics.json";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using a FontDefinition (matching the file extension)
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);

            // Retrieve metrics
            double ascender = font.Metrics.Ascender;
            double descender = font.Metrics.Descender;

            // Example text that may contain missing glyphs
            string sampleText = "Hello, 世界!";
            GlyphId[] glyphIds = font.GetGlyphsForText(sampleText);

            // Detect missing glyphs (simple length check)
            if (glyphIds.Length < sampleText.Length)
            {
                Console.Error.WriteLine("Warning: Some characters in the sample text are missing from the font.");
            }

            // Build a plain JSON object (no SDK objects)
            var jsonObject = new
            {
                FontName = font.FontName,
                Ascender = ascender,
                Descender = descender
            };

            // Serialize to JSON and write to file
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"Processed font: {font.FontName}, {font.NumGlyphs} glyphs");
            Console.WriteLine($"Metrics saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
