using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/Montserrat-Regular-offset.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create a FontFileDefinition with a custom offset of 128 bytes
    FontFileDefinition fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath), 128);

    // Create a FontDefinition for a TrueType font
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Save the font unchanged to the output path
    font.Save(outputPath);

    // Print a short summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
