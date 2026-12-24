using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;
using Aspose.Font;
using System.Reflection;

string inputPath = "samples/Montserrat-Regular.woff2";
if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

string outputPath = "output/Montserrat-Regular_metrics.txt";
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    using var writer = new StreamWriter(outputPath);
    writer.WriteLine($"FontName: {font.FontName}");
    writer.WriteLine($"FontFamily: {font.FontFamily}");
    writer.WriteLine($"NumGlyphs: {font.NumGlyphs}");
    writer.WriteLine($"FontStyle: {font.FontStyle}");
    writer.WriteLine($"FontType: {font.FontType}");

    var metrics = font.Metrics;
    if (metrics != null)
    {
        var metricType = metrics.GetType();
        foreach (var prop in metricType.GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            try
            {
                var value = prop.GetValue(metrics);
                writer.WriteLine($"{prop.Name}: {value}");
            }
            catch
            {
                // ignore properties that cannot be read
            }
        }
    }

    writer.Flush();

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) metrics exported to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
