using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/glyphs.json";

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
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Extract bounding boxes for all glyphs
    var glyphIds = font.GetAllGlyphIds();
    var boxes = new List<object>(glyphIds.Length);
    foreach (var gid in glyphIds)
    {
        var glyph = font.GetGlyphById(gid);
        var bbox = glyph.GlyphBBox; // Expected to have XMin, YMin, XMax, YMax
        boxes.Add(new
        {
            GlyphId = gid.ToString(),
            XMin = bbox.XMin,
            YMin = bbox.YMin,
            XMax = bbox.XMax,
            YMax = bbox.YMax
        });
    }

    // Serialize to JSON
    var json = JsonSerializer.Serialize(boxes, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) -> {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
