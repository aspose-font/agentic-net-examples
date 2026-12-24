using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/fonttype.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Create FontFileDefinition and FontDefinition for the CFF font
    var fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));
    var fontDef = new FontDefinition(FontType.CFF, fileDef);

    // Open the font using the FontDefinition
    Font font = Font.Open(fontDef);

    // Retrieve FontType and FileExtension
    string fontTypeStr = fontDef.FontType.ToString();
    string fileExtension = fileDef.FileExtension;

    // Write information to the output text file
    File.WriteAllText(outputPath, $"FontType: {fontTypeStr}{Environment.NewLine}FileExtension: {fileExtension}");

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - FontType: {fontTypeStr}, FileExtension: {fileExtension}, Output: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
