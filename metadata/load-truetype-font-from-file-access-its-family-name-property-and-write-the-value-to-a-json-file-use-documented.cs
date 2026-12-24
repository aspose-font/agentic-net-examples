using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/fontFamily.json";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Access the family name
    string familyName = font.FontFamily ?? "(none)";

    // Write to JSON
    var jsonObject = new { FamilyName = familyName };
    string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary
    Console.WriteLine($"Font family: {familyName}");
    Console.WriteLine($"JSON written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
