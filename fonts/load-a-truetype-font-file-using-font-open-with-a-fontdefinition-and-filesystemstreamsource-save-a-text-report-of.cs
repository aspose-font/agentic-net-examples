using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/font_report.txt";

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    string report = $"Font type: {font.FontType}{Environment.NewLine}Font name: {font.FontName}{Environment.NewLine}Glyph count: {font.NumGlyphs}";
    File.WriteAllText(outputPath, report);

    Console.WriteLine($"Loaded {font.FontName} ({font.NumGlyphs} glyphs). Report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
