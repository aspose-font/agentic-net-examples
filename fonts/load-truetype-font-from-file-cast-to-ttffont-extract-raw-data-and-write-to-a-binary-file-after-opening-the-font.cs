using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/Montserrat-Regular.raw";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Extract raw font data by copying the original file bytes
    byte[] rawData = File.ReadAllBytes(inputPath);

    // Ensure output directory exists
    string outDir = Path.GetDirectoryName(outputPath);
    Directory.CreateDirectory(outDir);

    // Write raw data to output file
    File.WriteAllBytes(outputPath, rawData);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved raw data to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
