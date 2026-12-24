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

    string outputPath = "output/Converted.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    FontDefinition fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    Font ttfFont = font.Convert(FontType.TTF);

    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
    ttfFont.FontName = $"{ttfFont.FontName}_{timestamp}";

    ttfFont.Save(outputPath);

    Console.WriteLine($"Converted font: {ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
