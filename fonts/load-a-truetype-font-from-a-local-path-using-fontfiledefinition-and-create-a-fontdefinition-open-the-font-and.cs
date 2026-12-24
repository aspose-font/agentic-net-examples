using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/font_report.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font using FontFileDefinition and FontDefinition
    FontFileDefinition fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);
    Font font = Font.Open(fontDef);

    // Prepare report content
    string report = $"Font Name: {font.FontName}{Environment.NewLine}" +
                    $"Font Type: {font.FontType}{Environment.NewLine}" +
                    $"Glyph Count: {font.NumGlyphs}{Environment.NewLine}" +
                    $"Family: {font.FontFamily}{Environment.NewLine}" +
                    $"Style: {font.Style}{Environment.NewLine}";

    // Write report to output file
    File.WriteAllText(outputPath, report);

    // Print summary
    Console.WriteLine($"Loaded {font.FontName} ({font.NumGlyphs} glyphs), type {font.FontType}. Report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
