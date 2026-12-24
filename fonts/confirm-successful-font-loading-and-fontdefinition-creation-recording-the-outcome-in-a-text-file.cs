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

    // Load the font using FontDefinition
    FontDefinition fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Prepare summary
    string summary = $"FontName: {font.FontName}{Environment.NewLine}GlyphCount: {font.NumGlyphs}{Environment.NewLine}Source: {inputPath}{Environment.NewLine}OutputFile: {outputPath}";

    // Write summary to output file
    File.WriteAllText(outputPath, summary);

    // Print short summary to console
    Console.WriteLine($"Loaded font \"{font.FontName}\" with {font.NumGlyphs} glyphs. Summary written to {outputPath}.");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
