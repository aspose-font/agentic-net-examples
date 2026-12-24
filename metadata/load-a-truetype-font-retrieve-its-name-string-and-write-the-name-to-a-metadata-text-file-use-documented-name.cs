using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/metadata.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the TrueType font
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve font name and glyph count
    string fontName = font.FontName ?? "(none)";
    int glyphCount = font.NumGlyphs;

    // Write metadata to output file
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine($"Font Name: {fontName}");
        writer.WriteLine($"Glyph Count: {glyphCount}");
    }

    // Summary output
    Console.WriteLine($"Processed font \"{fontName}\" with {glyphCount} glyphs. Metadata written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
