using System;
using System.IO;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/SourceCodePro-Regular_metrics.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

    // Load the font using a FontDefinition
    var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Extract metrics via reflection to project plain values
    IFontMetrics metrics = font.Metrics;
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine($"FontName: {font.FontName}");
        writer.WriteLine($"FontFamily: {font.FontFamily}");
        writer.WriteLine($"NumGlyphs: {font.NumGlyphs}");
        writer.WriteLine($"FontType: {font.FontType}");
        writer.WriteLine($"FontStyle: {font.FontStyle}");
        writer.WriteLine();
        writer.WriteLine("Metrics:");
        PropertyInfo[] metricProps = metrics.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
        foreach (var prop in metricProps)
        {
            if (prop.CanRead)
            {
                object? value = prop.GetValue(metrics);
                writer.WriteLine($"{prop.Name}: {value}");
            }
        }
    }

    // Summary output
    Console.WriteLine($"Exported metrics for {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
