using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/extension.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Create FontFileDefinition using FileInfo (extension calculated automatically)
    var fileInfo = new FileInfo(inputPath);
    FontFileDefinition fontFileDef = new FontFileDefinition(fileInfo);

    // Create FontDefinition for a TTF font
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fontFileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Retrieve the calculated file extension from FontFileDefinition
    string extension = fontFileDef.FileExtension;

    // Write the extension to the output text file
    File.WriteAllText(outputPath, extension);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Extension saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
