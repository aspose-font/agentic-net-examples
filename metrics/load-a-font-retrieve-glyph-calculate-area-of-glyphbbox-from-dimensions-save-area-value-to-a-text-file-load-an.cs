using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Default input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/area.txt";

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
    var fontDef = new FontDefinition(
        FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Choose a character to retrieve its glyph (e.g., 'A')
    char character = 'A';
    GlyphId glyphId = font.Encoding.DecodeToGid(character);
    Glyph glyph = font.GetGlyphById(glyphId);

    // Handle missing or empty glyphs
    if (glyph == null || glyph.IsEmpty)
    {
        Console.Error.WriteLine($"Glyph for character '{character}' is missing or empty.");
        Environment.ExitCode = 1;
        return;
    }

    // Calculate area of the glyph's bounding box
    var bbox = glyph.GlyphBBox;
    double width = bbox.XMax - bbox.XMin;
    double height = bbox.YMax - bbox.YMin;
    double area = width * height;

    // Save the area value to a text file
    File.WriteAllText(outputPath, area.ToString("F2"));

    // Print summary
    Console.WriteLine($"Font: {font.FontName}, Glyph ID: {glyphId}, Area: {area:F2}, Saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
