using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Ttf;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/hmtx.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font as TrueType
    Font font = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Access horizontal metrics table (optional)
    var hmtxTable = ttfFont.TtfTables?.HmtxTable;
    bool hmtxTablePresent = hmtxTable != null;

    // Access font metrics
    TtfFontMetrics ttfMetrics = ttfFont.Metrics as TtfFontMetrics;

    // Prepare data for JSON output
    var outputData = new
    {
        FontName = ttfFont.FontName,
        GlyphCount = ttfFont.NumGlyphs,
        UnitsPerEM = ttfMetrics?.UnitsPerEM,
        Ascender = ttfMetrics?.Ascender,
        Descender = ttfMetrics?.Descender,
        HmtxTablePresent = hmtxTablePresent
    };

    // Serialize to JSON
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(outputData, jsonOptions);

    // Write JSON to file
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Processed font: {ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs). Output written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
