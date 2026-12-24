using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/GlyphCountTrueType.json";

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);
    int glyphCount = font.NumGlyphs;

    var json = JsonSerializer.Serialize(new { GlyphCount = glyphCount }, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    Console.WriteLine($"Font '{font.FontName}' has {glyphCount} glyphs. JSON saved to {outputPath}.");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
