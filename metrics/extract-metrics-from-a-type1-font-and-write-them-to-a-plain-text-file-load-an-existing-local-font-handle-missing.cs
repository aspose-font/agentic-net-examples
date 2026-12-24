using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Type1;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/metrics.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the Type1 (CFF) font
    var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Extract metrics
    var metrics = font.Metrics;
    double typoAscender = metrics.TypoAscender;
    double typoDescender = metrics.TypoDescender;
    uint unitsPerEm = metrics.UnitsPerEM;

    // Write metrics to plain text file
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine($"FontName: {font.FontName}");
        writer.WriteLine($"NumGlyphs: {font.NumGlyphs}");
        writer.WriteLine($"TypoAscender: {typoAscender}");
        writer.WriteLine($"TypoDescender: {typoDescender}");
        writer.WriteLine($"UnitsPerEM: {unitsPerEm}");
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) metrics saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
