using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/fontInfo.json";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast the loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Extract name table information
    string fontName = ttfFont.FontName ?? "null";
    string fontFamily = ttfFont.FontFamily ?? "null";
    string style = ttfFont.Style ?? "null";
    int numGlyphs = ttfFont.NumGlyphs;
    string fontNames = ttfFont.FontNames?.ToString() ?? "null";

    var info = new
    {
        FontName = fontName,
        FontFamily = fontFamily,
        Style = style,
        NumGlyphs = numGlyphs,
        FontNames = fontNames
    };

    // Serialize to JSON and save
    string json = JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Processed font \"{fontName}\" with {numGlyphs} glyphs. JSON saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
