using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/fontInfo.json";

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create FontFileDefinition with explicit "cff" extension
            var fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));

            // Create FontDefinition using the overload that includes the file extension
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));

            // Open the font
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Gather information
            var info = new
            {
                FontName = font.FontName,
                NumGlyphs = font.NumGlyphs,
                FileExtension = fileDef.FileExtension
            };

            // Serialize to JSON
            string json = JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to output file
            File.WriteAllText(outputPath, json);

            // Summary output
            Console.WriteLine($"Loaded {info.FontName} ({info.NumGlyphs} glyphs), extension '{info.FileExtension}'. Info saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
