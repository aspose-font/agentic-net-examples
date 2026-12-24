using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/report.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the font
    var fontDef = new FontDefinition(
        FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve glyph identifier for character 'A'
    var glyphId = font.Encoding.UnicodeToGid('A');

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Write report
    string report = $"Glyph ID for 'A': {glyphId}\n" +
                    $"Font Name: {font.FontName}\n" +
                    $"Number of Glyphs: {font.NumGlyphs}\n";
    File.WriteAllText(outputPath, report);

    // Summary output
    Console.WriteLine($"Processed font '{font.FontName}' ({font.NumGlyphs} glyphs). Glyph ID for 'A' = {glyphId}. Report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
