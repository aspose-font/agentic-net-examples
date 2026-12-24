using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/font-metadata.json";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    var metadata = new
    {
        FontName = font.FontName,
        FontFamily = font.FontFamily
    };

    string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    Console.WriteLine($"Extracted metadata for '{font.FontName}' (family: {font.FontFamily}) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
