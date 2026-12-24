using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/Montserrat-Regular.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    var fontDefinition = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    Font ttfFont = font.Convert(FontType.TTF);

    ttfFont.Save(outputPath);

    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to TTF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
