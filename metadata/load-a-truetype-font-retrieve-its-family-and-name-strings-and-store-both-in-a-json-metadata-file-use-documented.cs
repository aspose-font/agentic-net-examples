using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/font-metadata.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the TrueType font
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve family and name strings
    string family = font.FontFamily ?? "N/A";
    string name = font.FontName ?? "N/A";

    // Prepare metadata object
    var metadata = new
    {
        Family = family,
        Name = name
    };

    // Serialize to JSON
    string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });

    // Write JSON to output file
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Font loaded: {name}");
    Console.WriteLine($"Family: {family}");
    Console.WriteLine($"Metadata saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
