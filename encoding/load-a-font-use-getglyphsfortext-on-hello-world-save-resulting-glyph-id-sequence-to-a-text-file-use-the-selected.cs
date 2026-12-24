using System;
using System.IO;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/glyphs.txt";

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
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Get glyph IDs for the text
    string text = "Hello World";
    GlyphId[] glyphIds = font.GetGlyphsForText(text);

    // Convert glyph IDs to strings
    string[] lines = glyphIds.Select(g => g.ToString()).ToArray();

    // Save glyph ID sequence to a text file
    File.WriteAllLines(outputPath, lines);

    // Print summary
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Processed text: \"{text}\" -> {glyphIds.Length} glyph IDs");
    Console.WriteLine($"Glyph IDs saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
