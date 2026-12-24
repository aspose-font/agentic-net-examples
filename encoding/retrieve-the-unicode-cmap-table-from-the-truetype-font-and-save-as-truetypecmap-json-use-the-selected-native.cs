using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/TrueTypeCmap.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Build Unicode cmap dictionary (code point -> glyph id string or null)
    var cmap = new Dictionary<string, string?>();
    for (uint cp = 0; cp <= 0xFFFF; cp++)
    {
        var gid = font.Encoding.UnicodeToGid(cp);
        string key = $"U+{cp:X4}";
        cmap[key] = gid?.ToString();
    }

    // Serialize to JSON (include null values)
    var jsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never
    };
    string json = JsonSerializer.Serialize(cmap, jsonOptions);
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) cmap saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
