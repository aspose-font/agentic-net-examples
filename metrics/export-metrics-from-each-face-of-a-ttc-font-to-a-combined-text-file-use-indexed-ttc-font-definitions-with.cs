using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/Montserrat-Regular_metrics.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create a FontDefinition for a TrueType (TTF) font
    var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));

    // Open the font
    Font font = Font.Open(fontDef);

    // Gather simple metric information
    string fontName = font.FontName ?? "Unnamed";
    string fontFamily = font.FontFamily ?? "Unknown";
    string fontStyle = font.Style ?? "Regular";
    int glyphCount = font.NumGlyphs;
    string fontType = font.FontType.ToString();

    // Write metrics to the output text file
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine($"Font Name   : {fontName}");
        writer.WriteLine($"Family      : {fontFamily}");
        writer.WriteLine($"Style       : {fontStyle}");
        writer.WriteLine($"Font Type   : {fontType}");
        writer.WriteLine($"Glyph Count : {glyphCount}");
    }

    // Summary output
    Console.WriteLine($"Exported metrics for {fontName} ({glyphCount} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
