using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    const string inputPath = "samples/Montserrat-Regular.cff";
    const string outputPath = "output/font-metadata.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load font bytes
    byte[] fontBytes = File.ReadAllBytes(inputPath);
    var streamSource = new ByteContentStreamSource(fontBytes);

    // Create FontDefinition for CFF font
    var fontDef = new FontDefinition(FontType.CFF, "cff", streamSource);

    // Open the font
    Font font = Font.Open(fontDef);

    // Extract metadata
    var metadata = new
    {
        FontName = font.FontName,
        FontFamily = font.FontFamily,
        Style = font.Style,
        NumGlyphs = font.NumGlyphs,
        FontType = font.FontType.ToString()
    };

    // Serialize to JSON
    string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Loaded {font.FontName} ({font.NumGlyphs} glyphs). Metadata saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
