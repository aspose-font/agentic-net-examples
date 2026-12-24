using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fontInfo.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Read font bytes
    byte[] fontBytes = File.ReadAllBytes(inputPath);

    // Create a ByteContentStreamSource from the bytes
    ByteContentStreamSource byteSource = new ByteContentStreamSource(fontBytes);

    // Create FontFileDefinition (extension must be provided explicitly)
    FontFileDefinition fileDef = new FontFileDefinition("ttf", byteSource);

    // Create FontDefinition using the FontFileDefinition
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Retrieve the file extension from the retained FontFileDefinition
    string extension = fileDef.FileExtension;

    // Write the extension to a JSON file
    var jsonObj = new { FileExtension = extension };
    string json = JsonSerializer.Serialize(jsonObj);
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Font \"{font.FontName}\" opened. Extension \"{extension}\" written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
