using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input font path (hardcoded)
    string inputPath = "samples/SourceCodePro-Regular.otf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(
        FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Extract required metrics
    var metrics = font.Metrics;
    double ascender = metrics.Ascender;
    double descender = metrics.Descender;
    double typoAscender = metrics.TypoAscender;
    double typoDescender = metrics.TypoDescender;
    uint unitsPerEm = metrics.UnitsPerEM;

    // Prepare report content
    string report = $"Font Name: {font.FontName}{Environment.NewLine}" +
                    $"Glyph Count: {font.NumGlyphs}{Environment.NewLine}" +
                    $"Ascender: {ascender}{Environment.NewLine}" +
                    $"Descender: {descender}{Environment.NewLine}" +
                    $"TypoAscender: {typoAscender}{Environment.NewLine}" +
                    $"TypoDescender: {typoDescender}{Environment.NewLine}" +
                    $"UnitsPerEM: {unitsPerEm}{Environment.NewLine}";

    // Output report path (hardcoded)
    string outputPath = "output/metrics.txt";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Write report to file
    File.WriteAllText(outputPath, report);

    // Summary to console
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) metrics saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
