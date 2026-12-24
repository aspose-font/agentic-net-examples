using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input and output paths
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

    // Read font bytes and create a ByteContentStreamSource
    byte[] fontBytes = File.ReadAllBytes(inputPath);
    ByteContentStreamSource byteSource = new ByteContentStreamSource(fontBytes);

    // Create FontFileDefinition with explicit file extension
    FontFileDefinition fileDef = new FontFileDefinition("ttf", byteSource);

    // Create FontDefinition and open the font
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);
    Font font = Font.Open(fontDef);

    // Retrieve the file extension from the retained FontFileDefinition
    string fileExtension = fileDef.FileExtension;

    // Write the font type (enum) to the output text file
    File.WriteAllText(outputPath, $"FontType: {font.FontType}{Environment.NewLine}FileExtension: {fileExtension}");

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Type written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
