using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input and output paths (hard‑coded)
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/glyph_bbox.json";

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
    Font font = Font.Open(FontType.CFF, inputPath);

    // Use the GlyphAccessor (accessed but actual glyph retrieval via Font API)
    var accessor = font.GlyphAccessor;

    // Choose a character that is expected to exist in the font
    char character = 'A';
    var glyphId = font.Encoding.DecodeToGid(character);

    // Retrieve the glyph
    var glyph = font.GetGlyphById(glyphId);

    if (glyph == null || glyph.IsEmpty)
    {
        Console.WriteLine($"Glyph for character '{character}' not found or empty.");
    }
    else
    {
        // Extract the bounding box (project to plain values)
        var bbox = glyph.GlyphBBox;
        var bboxData = new
        {
            XMin = bbox.XMin,
            YMin = bbox.YMin,
            XMax = bbox.XMax,
            YMax = bbox.YMax
        };

        // Serialize to JSON
        string json = JsonSerializer.Serialize(bboxData, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(outputPath, json);

        Console.WriteLine($"Saved glyph BBox for '{character}' to {outputPath}");
    }

    // Load a second font and demonstrate handling of a missing glyph
    string secondInput = "samples/SourceCodePro-Regular.otf";
    if (!File.Exists(secondInput))
    {
        Console.Error.WriteLine($"File not found: {secondInput}");
        Environment.ExitCode = 1;
        return;
    }

    Font secondFont = Font.Open(FontType.OTF, secondInput);
    var secondAccessor = secondFont.GlyphAccessor;

    // Attempt to retrieve a glyph for a character unlikely to exist
    char missingChar = '\uFFFF';
    var missingGlyphId = secondFont.Encoding.DecodeToGid(missingChar);
    var missingGlyph = secondFont.GetGlyphById(missingGlyphId);

    if (missingGlyph == null || missingGlyph.IsEmpty)
    {
        Console.WriteLine($"Glyph for character U+{(int)missingChar:X4} is missing in {secondFont.FontName}.");
    }
    else
    {
        Console.WriteLine($"Unexpectedly found glyph for character U+{(int)missingChar:X4}.");
    }

    // Summary
    Console.WriteLine($"Processed font: {font.FontName} ({font.NumGlyphs} glyphs).");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
