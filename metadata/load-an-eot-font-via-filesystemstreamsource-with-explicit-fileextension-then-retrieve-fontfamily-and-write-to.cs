using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Input font (WOFF2 format)
    string inputPath = "samples/Montserrat-Regular.woff2";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the font with explicit file extension
    var fileDef = new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath));
    var fontDef = new FontDefinition(FontType.TTF, fileDef);
    Font font = Font.Open(fontDef);

    // Retrieve FontFamily
    string fontFamily = font.FontFamily ?? "(null)";

    // Write JSON output
    string jsonOutputPath = "output/fontInfo.json";
    Directory.CreateDirectory(Path.GetDirectoryName(jsonOutputPath)!);
    var jsonObj = new { FontFamily = fontFamily };
    string json = JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(jsonOutputPath, json);

    // Summary
    Console.WriteLine($"Loaded font family: {fontFamily}");
    Console.WriteLine($"JSON info written to: {jsonOutputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
