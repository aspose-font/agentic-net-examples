using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/font_metadata.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load font bytes
    byte[] fontBytes = File.ReadAllBytes(inputPath);
    var streamSource = new ByteContentStreamSource(fontBytes);

    // Create FontDefinition for CFF font
    var fontDef = new FontDefinition(FontType.CFF, "cff", streamSource);

    // Open the font
    Font font = Font.Open(fontDef);

    // Extract metadata
    string fontName = font.FontName ?? "N/A";
    string fontFamily = font.FontFamily ?? "N/A";
    string style = font.Style ?? "N/A";
    int glyphCount = font.NumGlyphs;

    // Prepare CSV content
    string[] csvLines =
    {
        "Property,Value",
        $"FontName,{fontName}",
        $"FontFamily,{fontFamily}",
        $"Style,{style}",
        $"NumGlyphs,{glyphCount}"
    };

    // Write CSV file
    File.WriteAllLines(outputPath, csvLines);

    // Summary output
    Console.WriteLine($"Loaded CFF font: {fontName}, family: {fontFamily}, style: {style}, glyphs: {glyphCount}.");
    Console.WriteLine($"Metadata CSV saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
