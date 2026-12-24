using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/extension.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Read font bytes
    byte[] fontBytes = File.ReadAllBytes(inputPath);

    // Create stream source from byte array
    var streamSource = new ByteContentStreamSource(fontBytes);

    // Create FontFileDefinition with explicit extension
    var fileDefinition = new FontFileDefinition("cff", streamSource);

    // Create FontDefinition for CFF font
    var fontDefinition = new FontDefinition(FontType.CFF, fileDefinition);

    // Open the font
    Font font = Font.Open(fontDefinition);

    // Retrieve the file extension from the retained FontFileDefinition
    string resolvedExtension = font.FontDefinition.FileDefinitions[0].FileExtension;

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Write CSV file
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine("FileExtension");
        writer.WriteLine(resolvedExtension);
    }

    // Summary output
    Console.WriteLine($"Font \"{font.FontName}\" opened. Resolved extension: {resolvedExtension}. CSV written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
