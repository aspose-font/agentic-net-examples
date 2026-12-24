using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/Montserrat-Regular.cff";
string outputPath = "output/font-metadata.json";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}
Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

try
{
    var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    var metadata = new
    {
        FontName = font.FontName,
        FontFamily = font.FontFamily,
        Style = font.Style,
        NumGlyphs = font.NumGlyphs
    };

    string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    Console.WriteLine($"Font \"{font.FontName}\" ({font.NumGlyphs} glyphs) metadata saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
