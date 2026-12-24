using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/PostScriptReport.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Open the TrueType font
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Build report with PostScript name information
    string report = $"Font Name: {font.FontName}{Environment.NewLine}";
    report += $"Number of Glyphs: {font.NumGlyphs}{Environment.NewLine}";
    report += $"PostScript Names:{Environment.NewLine}";
    report += $"{font.PostscriptNames}{Environment.NewLine}";

    // Write report to file
    File.WriteAllText(outputPath, report);

    // Summary output
    Console.WriteLine($"Processed font \"{font.FontName}\". Report written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
