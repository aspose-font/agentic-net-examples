using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fontinfo.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Read font data into a byte array
    byte[] fontData = File.ReadAllBytes(inputPath);

    // Open the TrueType font from the byte array
    Font font = Font.Open(FontType.TTF, fontData);

    // Access font metadata
    string familyName = font.FontFamily ?? "N/A";
    string fontName = font.FontName ?? "N/A";
    int glyphCount = font.NumGlyphs;

    // Prepare JSON object
    var fontInfo = new
    {
        FontFamily = familyName,
        FontName = fontName,
        GlyphCount = glyphCount,
        InputPath = inputPath,
        OutputPath = outputPath
    };

    // Serialize to JSON with indentation
    string json = JsonSerializer.Serialize(fontInfo, new JsonSerializerOptions { WriteIndented = true });

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Write JSON to file
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Font '{fontName}' (family: {familyName}) with {glyphCount} glyphs saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
