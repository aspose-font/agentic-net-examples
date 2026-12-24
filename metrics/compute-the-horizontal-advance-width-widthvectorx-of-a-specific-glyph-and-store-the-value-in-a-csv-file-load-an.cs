using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/glyph_width.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Character to analyze
    char character = 'A';

    // Get glyph id and glyph
    GlyphId glyphId = font.Encoding.DecodeToGid(character);
    Glyph glyph = font.GetGlyphById(glyphId);

    // Determine width (handle missing glyph)
    bool missingGlyph = glyph == null || glyph.IsEmpty;
    double width = 0;
    if (!missingGlyph)
    {
        // WidthVectorX is the horizontal advance width
        width = glyph.WidthVectorX;
    }

    // Write CSV
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine("Character,WidthVectorX");
        if (missingGlyph)
            writer.WriteLine($"{character},");
        else
            writer.WriteLine($"{character},{width}");
    }

    // Summary output
    if (missingGlyph)
        Console.WriteLine($"Glyph for '{character}' not found in font {font.FontName}. CSV written to {outputPath}.");
    else
        Console.WriteLine($"Glyph '{character}' in font {font.FontName} has WidthVectorX={width}. CSV written to {outputPath}.");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
