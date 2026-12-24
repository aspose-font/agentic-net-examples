using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Define input and output paths
    string inputPath = Path.Combine("samples", "Montserrat-Regular.ttf");
    string outputPath = Path.Combine("output", "Montserrat-Regular-copy.ttf");

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create FontDefinition for the TrueType font
    FontDefinition fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));

    // Open the font
    Font font = Font.Open(fontDef);

    // Save the font to the new location
    font.Save(outputPath);

    // Print summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
