using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/glyph_A.json";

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

    // Get glyph ID for character 'A'
    GlyphId glyphId = font.Encoding.UnicodeToGid('A');

    // Retrieve the glyph
    Glyph glyph = font.GetGlyphById(glyphId);

    if (glyph == null || glyph.IsEmpty)
    {
        Console.Error.WriteLine("Glyph for character 'A' is missing or empty.");
        Environment.ExitCode = 1;
        return;
    }

    // Extract bounding box
    var bbox = glyph.GlyphBBox;

    var result = new
    {
        Character = "A",
        GlyphId = glyphId.ToString(),
        BoundingBox = new
        {
            XMin = bbox.XMin,
            YMin = bbox.YMin,
            XMax = bbox.XMax,
            YMax = bbox.YMax
        }
    };

    // Write JSON file
    string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - glyph 'A' saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
