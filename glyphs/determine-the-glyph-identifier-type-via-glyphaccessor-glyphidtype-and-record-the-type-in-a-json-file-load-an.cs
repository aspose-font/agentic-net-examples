using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/fontInfo.json";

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

    // Determine GlyphIdType
    GlyphIdType glyphIdType = font.GlyphAccessor.GlyphIdType;

    // Prepare data for JSON (plain values only)
    var info = new
    {
        FontName = font.FontName,
        GlyphIdType = glyphIdType.ToString(),
        GlyphCount = font.NumGlyphs
    };

    // Serialize to JSON
    string json = JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true });

    // Write JSON to file
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Font '{font.FontName}' processed. GlyphIdType: {glyphIdType}. Output written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
