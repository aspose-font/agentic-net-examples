using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/Montserrat-Regular.woff";
if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

string outputPath = "output/source_woff.ttf";
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    using var outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.TTF);

    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
