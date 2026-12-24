using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/descender.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font definition and open the font
    FontDefinition fontDef = FontDefinition.Open(inputPath, FontType.CFF);
    Font font = Font.Open(fontDef);

    // Read the descender metric
    double descender = font.Metrics.Descender;

    // Write report
    string report = $"Font: {font.FontName}{Environment.NewLine}Descender: {descender}";
    File.WriteAllText(outputPath, report);

    // Summary output
    Console.WriteLine($"Processed {font.FontName}, descender {descender}, report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
