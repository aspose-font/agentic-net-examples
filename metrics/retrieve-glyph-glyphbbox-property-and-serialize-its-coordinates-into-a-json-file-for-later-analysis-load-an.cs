using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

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
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    var glyphInfos = new List<object>();

    foreach (GlyphId gid in glyphIds)
    {
        Glyph glyph = font.GetGlyphById(gid);
        if (glyph == null || glyph.IsEmpty)
            continue;

        var bbox = glyph.GlyphBBox;
        if (bbox == null)
            continue;

        // Project plain values (using reflection to be safe about property names)
        double xMin = 0, yMin = 0, xMax = 0, yMax = 0;
        var type = bbox.GetType();
        var propXMin = type.GetProperty("XMin") ?? type.GetProperty("XMin") ?? type.GetProperty("X");
        var propYMin = type.GetProperty("YMin") ?? type.GetProperty("YMin") ?? type.GetProperty("Y");
        var propXMax = type.GetProperty("XMax") ?? type.GetProperty("XMax");
        var propYMax = type.GetProperty("YMax") ?? type.GetProperty("YMax");

        if (propXMin != null) xMin = Convert.ToDouble(propXMin.GetValue(bbox));
        if (propYMin != null) yMin = Convert.ToDouble(propYMin.GetValue(bbox));
        if (propXMax != null) xMax = Convert.ToDouble(propXMax.GetValue(bbox));
        if (propYMax != null) yMax = Convert.ToDouble(propYMax.GetValue(bbox));

        glyphInfos.Add(new
        {
            GlyphId = gid.ToString(),
            XMin = xMin,
            YMin = yMin,
            XMax = xMax,
            YMax = yMax
        });
    }

    // Serialize to JSON
    string json = JsonSerializer.Serialize(glyphInfos, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Output written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
