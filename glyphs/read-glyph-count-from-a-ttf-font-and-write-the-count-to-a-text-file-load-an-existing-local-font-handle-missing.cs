using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/glyphcount.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Get glyph count
    int glyphCount = font.NumGlyphs;

    // Write count to output file
    File.WriteAllText(outputPath, glyphCount.ToString());

    // Summary
    Console.WriteLine($"{font.FontName} ({glyphCount} glyphs) written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
