using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/report.txt";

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
    var fontDef = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve vertical metrics
    var metrics = font.Metrics;
    double ascender = metrics.Ascender;
    double descender = metrics.Descender;
    double totalVerticalMetric = ascender - descender;

    // Create report content
    string report = $"Font: {font.FontName}{Environment.NewLine}" +
                    $"Ascender: {ascender}{Environment.NewLine}" +
                    $"Descender: {descender}{Environment.NewLine}" +
                    $"TotalVerticalMetric (Ascender - Descender): {totalVerticalMetric}{Environment.NewLine}";

    // Write report to file
    File.WriteAllText(outputPath, report);

    // Summary output
    Console.WriteLine($"Processed font \"{font.FontName}\". Total vertical metric: {totalVerticalMetric}. Report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
