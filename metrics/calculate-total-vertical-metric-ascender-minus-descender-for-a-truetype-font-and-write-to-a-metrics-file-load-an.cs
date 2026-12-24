using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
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

    // Load the TrueType font
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve metrics
    var metrics = font.Metrics;
    double ascender = metrics.TypoAscender;
    double descender = metrics.TypoDescender;
    double totalVerticalMetric = ascender - descender;

    // Write metrics to output file
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine($"FontName: {font.FontName}");
        writer.WriteLine($"NumGlyphs: {font.NumGlyphs}");
        writer.WriteLine($"Ascender: {ascender}");
        writer.WriteLine($"Descender: {descender}");
        writer.WriteLine($"TotalVerticalMetric: {totalVerticalMetric}");
    }

    // Summary output
    Console.WriteLine($"Processed {font.FontName} ({font.NumGlyphs} glyphs). Metrics saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
