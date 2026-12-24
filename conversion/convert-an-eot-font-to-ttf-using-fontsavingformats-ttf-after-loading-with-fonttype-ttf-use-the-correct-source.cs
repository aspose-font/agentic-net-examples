using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/Montserrat-Regular-converted.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load font (treated as TTF source) with correct extension
    var fontDefinition = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );

    Font font = Font.Open(fontDefinition);

    // Save as TTF using explicit FontSavingFormats value
    using (var outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary output
    Console.WriteLine($"Converted: {font.FontName} ({font.NumGlyphs} glyphs) -> {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
