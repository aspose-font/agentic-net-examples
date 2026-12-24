using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Input and output paths (hardcoded)
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/font_glyphs.json";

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

    // Text to process
    string text = "font";

    // Retrieve glyph identifiers for the text
    GlyphId[] glyphIds = font.GetGlyphsForText(text);

    var boxes = new List<GlyphBoxInfo>();

    for (int i = 0; i < glyphIds.Length; i++)
    {
        GlyphId gid = glyphIds[i];
        Glyph glyph = font.GetGlyphById(gid);

        // Skip missing or empty glyphs
        if (glyph == null || (glyph.IsEmpty))
            continue;

        // Extract bounding box (project plain values)
        var bbox = glyph.GlyphBBox; // Assuming GlyphBBox property exists
        if (bbox != null)
        {
            boxes.Add(new GlyphBoxInfo(
                Character: text[i],
                GlyphId: gid.ToString(),
                XMin: bbox.XMin,
                YMin: bbox.YMin,
                XMax: bbox.XMax,
                YMax: bbox.YMax));
        }
    }

    // Serialize the bounding box information to JSON
    string json = JsonSerializer.Serialize(boxes, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Processed '{text}' -> {boxes.Count} glyph boxes saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

// Simple record to hold bounding box data
record GlyphBoxInfo(char Character, string GlyphId, double XMin, double YMin, double XMax, double YMax);
