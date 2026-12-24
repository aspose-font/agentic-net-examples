using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/glyphinfo.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the TrueType font
    Font font = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Extract required information
    string fontName = ttfFont.FontName;
    int glyphCount = ttfFont.NumGlyphs;
    bool hasTtfTables = ttfFont.TtfTables != null;

    // Prepare summary text
    string summary = $"Font Name: {fontName}{Environment.NewLine}" +
                     $"Glyph Count: {glyphCount}{Environment.NewLine}" +
                     $"Has TTF Tables: {hasTtfTables}{Environment.NewLine}" +
                     $"Source File: {inputPath}{Environment.NewLine}" +
                     $"Output File: {outputPath}{Environment.NewLine}";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Write summary to output file
    File.WriteAllText(outputPath, summary);

    // Print short summary to console
    Console.WriteLine($"Processed \"{fontName}\" with {glyphCount} glyphs. Info saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
