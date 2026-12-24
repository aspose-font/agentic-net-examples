using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input .cff file
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Read font bytes
    byte[] fontBytes = File.ReadAllBytes(inputPath);
    var streamSource = new ByteContentStreamSource(fontBytes);

    // Create FontDefinition for CFF font
    var fontDef = new FontDefinition(FontType.CFF, "cff", streamSource);

    // Open the font
    Font font = Font.Open(fontDef);

    // Retrieve FontType from FontDefinition
    string fontTypeText = font.FontDefinition.FontType.ToString();

    // Retrieve FileExtension from the underlying FontFileDefinition
    string fileExtension = font.FontDefinition.FileDefinitions.Length > 0
        ? font.FontDefinition.FileDefinitions[0].FileExtension
        : "unknown";

    // Output text file
    string outputPath = "output/fonttype.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
    File.WriteAllText(outputPath, fontTypeText);

    // Summary
    Console.WriteLine($"Font loaded: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"FontType: {font.FontDefinition.FontType}");
    Console.WriteLine($"FileExtension (from FontFileDefinition): {fileExtension}");
    Console.WriteLine($"Result written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
