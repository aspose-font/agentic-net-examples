using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs; // GlyphId and related types are defined here
using Aspose.Font.TtfHelpers; // HelpersFactory is defined in this namespace

try
{
    // Hard‑coded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/Montserrat-Regular.svg";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font (treated as TTF)
    var fontDefinition = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );

    Font font = Font.Open(fontDefinition);

    // Convert and save as SVG
    using var outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.SVG);

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) converted to SVG at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
