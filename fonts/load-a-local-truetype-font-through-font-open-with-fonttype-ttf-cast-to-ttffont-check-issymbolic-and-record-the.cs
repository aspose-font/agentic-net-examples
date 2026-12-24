using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/Montserrat-Regular.ttf";
if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

string outputPath = "output/report.json";
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    var fontDef = new FontDefinition(FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);
    var ttfFont = font as Aspose.Font.Ttf.TtfFont;
    if (ttfFont == null)
    {
        throw new InvalidOperationException("Loaded font is not a TrueType font.");
    }

    bool isSymbolic = ttfFont.IsSymbolic;
    int numGlyphs = font.NumGlyphs;
    string fontName = font.FontName;

    var report = new
    {
        FontName = fontName,
        NumGlyphs = numGlyphs,
        IsSymbolic = isSymbolic
    };

    string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    Console.WriteLine($"Processed \"{fontName}\": {numGlyphs} glyphs, IsSymbolic={isSymbolic}. Report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
