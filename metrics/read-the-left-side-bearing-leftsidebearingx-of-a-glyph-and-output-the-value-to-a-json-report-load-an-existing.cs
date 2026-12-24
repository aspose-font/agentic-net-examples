using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/report.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Choose a character to inspect
    char character = 'A';
    // Get glyph identifier for the character
    var glyphId = font.Encoding.UnicodeToGid(character);
    // Retrieve the glyph
    var glyph = font.GetGlyphById(glyphId);
    if (glyph == null)
    {
        Console.Error.WriteLine($"Glyph for character '{character}' not found in font.");
        Environment.ExitCode = 1;
        return;
    }

    // Read LeftSidebearingX (projected plain value)
    double leftSideBearingX = glyph.LeftSidebearingX;

    // Build JSON report
    var report = new
    {
        FontName = font.FontName,
        Glyph = character.ToString(),
        LeftSideBearingX = leftSideBearingX
    };
    string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

    // Write report to file
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Processed glyph '{character}' from font '{font.FontName}'. LeftSideBearingX = {leftSideBearingX}. Report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
