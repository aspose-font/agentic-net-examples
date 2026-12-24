using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Type1;

try
{
    // Input font (Type1/CFF) – hardcoded path
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Extract metrics
    double ascender = 0;
    double descender = 0;
    double typoAscender = 0;
    double typoDescender = 0;
    uint unitsPerEM = 0;

    var metrics = font.Metrics;
    if (metrics != null)
    {
        // Type1 specific metrics
        if (metrics is Type1FontMetrics type1Metrics)
        {
            ascender = type1Metrics.Ascender;
            descender = type1Metrics.Descender;
            unitsPerEM = type1Metrics.UnitsPerEM;
        }

        // Try to read TypoAscender / TypoDescender if present (e.g., TrueType)
        var typoAscProp = metrics.GetType().GetProperty("TypoAscender");
        if (typoAscProp != null && typoAscProp.GetValue(metrics) is double ta)
            typoAscender = ta;

        var typoDescProp = metrics.GetType().GetProperty("TypoDescender");
        if (typoDescProp != null && typoDescProp.GetValue(metrics) is double td)
            typoDescender = td;

        // UnitsPerEM may also be available via reflection for other font types
        var unitsProp = metrics.GetType().GetProperty("UnitsPerEM");
        if (unitsProp != null && unitsProp.GetValue(metrics) is uint u)
            unitsPerEM = u;
    }

    // Prepare JSON report
    var report = new
    {
        Ascender = ascender,
        Descender = descender,
        TypoAscender = typoAscender,
        TypoDescender = typoDescender,
        UnitsPerEM = unitsPerEM
    };

    // Output path – hardcoded
    string outputPath = "output/Type1Metrics.json";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Metrics JSON saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
