using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input .ttf font file (hardcoded)
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Create FontDefinition for TTF
    FontDefinition fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));

    // Open the font
    Font font = Font.Open(fontDef);

    // Retrieve the file extension from the underlying FontFileDefinition
    string fileExtension = string.Empty;
    FontFileDefinition[] fileDefs = font.FontDefinition.FileDefinitions;
    if (fileDefs != null && fileDefs.Length > 0)
    {
        fileExtension = fileDefs[0].FileExtension;
    }

    // Output text file (hardcoded)
    string outputPath = "output/fontExtension.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Write the extension to the output file
    File.WriteAllText(outputPath, fileExtension);

    // Summary
    Console.WriteLine($"Font \"{font.FontName}\" opened. Detected extension: \"{fileExtension}\". Written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
