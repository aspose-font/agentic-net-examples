using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Default input and output paths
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

    // Enumerate all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    // Convert glyph IDs to string representations for JSON
    string[] glyphIdStrings = new string[glyphIds.Length];
    for (int i = 0; i < glyphIds.Length; i++)
    {
        glyphIdStrings[i] = glyphIds[i].ToString();
    }

    // Serialize to JSON and write to file
    string json = JsonSerializer.Serialize(glyphIdStrings, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
