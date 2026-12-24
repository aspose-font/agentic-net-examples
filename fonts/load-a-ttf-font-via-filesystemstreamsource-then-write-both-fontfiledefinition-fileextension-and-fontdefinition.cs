using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/result.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create FontFileDefinition using explicit file extension and stream source
    FontFileDefinition fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));

    // Create FontDefinition from the FontFileDefinition
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);

    // Open the font using the FontDefinition
    Font font = Font.Open(fontDef);

    // Write FileExtension and FontType to the output text file
    string content = $"{fileDef.FileExtension}{Environment.NewLine}{fontDef.FontType}";
    File.WriteAllText(outputPath, content);

    // Summary output
    Console.WriteLine($"Font '{font.FontName}' loaded. Extension: {fileDef.FileExtension}, Type: {fontDef.FontType}. Output written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
