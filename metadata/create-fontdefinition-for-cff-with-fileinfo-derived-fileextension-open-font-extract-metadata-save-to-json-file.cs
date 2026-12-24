using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/font-metadata.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create FontDefinition for CFF using FileInfo-derived FileExtension
    var fileInfo = new FileInfo(inputPath);
    var fileDef = new FontFileDefinition(fileInfo);
    var fontDef = new FontDefinition(FontType.CFF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Extract metadata
    var metadata = new
    {
        FontName = font.FontName,
        FontFamily = font.FontFamily,
        FontStyle = font.FontStyle.ToString(),
        FontType = font.FontType.ToString(),
        GlyphCount = font.NumGlyphs
    };

    // Serialize to JSON
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(metadata, jsonOptions);
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs). Metadata saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
