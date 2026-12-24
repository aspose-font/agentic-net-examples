using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/Montserrat-Regular.cff";
if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

string outputPath = "output/font-metadata.json";
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    var metadata = new
    {
        FontName = font.FontName,
        FontFamily = font.FontFamily,
        Style = font.Style,
        NumGlyphs = font.NumGlyphs,
        PostscriptNames = font.PostscriptNames?.ToString()
    };

    string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    Console.WriteLine($"Loaded CFF font: {font.FontName} ({font.NumGlyphs} glyphs). Metadata saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
