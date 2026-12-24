using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/TrueTypeSummary.json";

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

    // Gather information
    string fontName = font.FontName;
    int glyphCount = font.NumGlyphs;
    bool basicLatinSupport = font.GetGlyphsForText("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz").Length > 0;

    // Create summary object
    var summary = new
    {
        FontName = fontName,
        GlyphCount = glyphCount,
        BasicLatinSupport = basicLatinSupport
    };

    // Serialize to JSON
    string json = JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Print short summary
    Console.WriteLine($"{fontName} ({glyphCount} glyphs) - Basic Latin support: {basicLatinSupport}");
    Console.WriteLine($"JSON summary written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
