using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/result.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Define the font using FontDefinition with FileSystemStreamSource
    FontDefinition fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));

    // Open the font
    Font font = Font.Open(fontDef);

    // Copy original font bytes to the output file
    byte[] fontData = File.ReadAllBytes(inputPath);
    File.WriteAllBytes(outputPath, fontData);

    // Print summary
    Console.WriteLine($"Font loaded: {font.FontName}");
    Console.WriteLine($"Glyph count: {font.NumGlyphs}");
    Console.WriteLine($"Output written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
