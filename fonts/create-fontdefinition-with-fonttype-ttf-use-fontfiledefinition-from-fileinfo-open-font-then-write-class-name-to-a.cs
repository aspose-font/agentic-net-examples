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
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create FontFileDefinition from FileInfo
    var fileInfo = new FileInfo(inputPath);
    FontFileDefinition fileDef = new FontFileDefinition(fileInfo);

    // Create FontDefinition with FontType.TTF
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Prepare data for JSON
    var jsonData = new
    {
        ClassName = font.GetType().FullName,
        FileExtension = fileDef.FileExtension
    };
    string jsonString = JsonSerializer.Serialize(jsonData, new JsonSerializerOptions { WriteIndented = true });

    // Write JSON to output file
    File.WriteAllText(outputPath, jsonString);

    // Print summary
    Console.WriteLine($"Font: {font.FontName}, Glyphs: {font.NumGlyphs}, JSON saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
