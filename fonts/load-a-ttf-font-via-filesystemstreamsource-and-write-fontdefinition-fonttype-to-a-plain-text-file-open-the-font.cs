using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fonttype.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create FontFileDefinition using FileSystemStreamSource
    FontFileDefinition fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));

    // Create FontDefinition for a TTF font
    FontDefinition fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));

    // Open the font via FontDefinition
    Font font = Font.Open(fontDef);

    // Retrieve FontType from FontDefinition
    string fontTypeText = font.FontDefinition.FontType.ToString();

    // Write FontType to output file
    File.WriteAllText(outputPath, fontTypeText);

    // Retrieve FileExtension from the retained FontFileDefinition
    string fileExtension = fileDef.FileExtension;

    // Print short summary
    Console.WriteLine($"Loaded font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"FontType written to: {outputPath}");
    Console.WriteLine($"FontDefinition.FontType: {font.FontDefinition.FontType}");
    Console.WriteLine($"Retained FontFileDefinition.FileExtension: {fileExtension}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
