using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/fontInfo.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve metadata
    string fontFamily = font.FontFamily;
    string fontName = font.FontName;

    // Create JSON object
    var info = new
    {
        FontFamily = string.IsNullOrEmpty(fontFamily) ? null : fontFamily,
        FontName = string.IsNullOrEmpty(fontName) ? null : fontName
    };
    string json = JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true });

    // Write JSON to file
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"FontFamily: {fontFamily ?? "N/A"}, FontName: {fontName ?? "N/A"}");
    Console.WriteLine($"JSON saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
