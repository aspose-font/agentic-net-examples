using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Default input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/glyph_A_bbox.txt";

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
    var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Text whose glyph we want
    string text = "A";

    // Get glyph identifiers for the text
    GlyphId[] glyphIds = font.GetGlyphsForText(text);
    if (glyphIds == null || glyphIds.Length == 0)
    {
        Console.Error.WriteLine($"Glyph not found for text: {text}");
        Environment.ExitCode = 1;
        return;
    }

    // Take the first glyph id
    GlyphId gid = glyphIds[0];

    // Retrieve the glyph
    Glyph glyph = font.GetGlyphById(gid);
    if (glyph == null)
    {
        Console.Error.WriteLine($"Unable to retrieve glyph for id: {gid}");
        Environment.ExitCode = 1;
        return;
    }

    // Extract bounding box (project plain values)
    var bbox = glyph.GlyphBBox; // Assuming GlyphBBox property exists
    string result = $"Glyph '{text}' bounding box:" + Environment.NewLine +
                    $"XMin: {bbox.XMin}" + Environment.NewLine +
                    $"YMin: {bbox.YMin}" + Environment.NewLine +
                    $"XMax: {bbox.XMax}" + Environment.NewLine +
                    $"YMax: {bbox.YMax}";

    // Write dimensions to output file
    File.WriteAllText(outputPath, result);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - extracted glyph '{text}'");
    Console.WriteLine($"Bounding box saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
