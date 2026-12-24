using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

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

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve SCapHeight from OS/2 table if available
    short sCapHeight = 0;
    if (font is TtfFont ttfFont && ttfFont.TtfTables?.Os2Table != null)
    {
        sCapHeight = ttfFont.TtfTables.Os2Table.SCapHeight;
    }

    // Retrieve Ascender from font metrics if available
    int ascender = 0;
    try
    {
        // IFontMetrics typically exposes Ascender as an int property
        var metrics = font.Metrics;
        var ascenderProp = metrics?.GetType().GetProperty("Ascender");
        if (ascenderProp != null)
        {
            ascender = Convert.ToInt32(ascenderProp.GetValue(metrics));
        }
    }
    catch
    {
        // If reflection fails, keep ascender as 0
    }

    // Prepare data for JSON output
    var result = new
    {
        FontName = font.FontName,
        GlyphCount = font.NumGlyphs,
        SCapHeight = sCapHeight,
        Ascender = ascender
    };

    // Serialize to JSON
    string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Output written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
