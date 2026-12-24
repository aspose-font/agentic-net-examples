using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/GlyphCountReportTrueType.csv";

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
    Font font = Font.Open(FontType.TTF, inputPath);

    // Gather required data
    string fontName = font.FontName ?? "Unnamed";
    int glyphCount = font.NumGlyphs;

    // Create CSV content
    string csvContent = "FontName,GlyphCount" + Environment.NewLine +
                        $"{fontName},{glyphCount}";

    // Write CSV file
    File.WriteAllText(outputPath, csvContent);

    // Summary output
    Console.WriteLine($"Font \"{fontName}\" has {glyphCount} glyphs. CSV written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
