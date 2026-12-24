using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font;
using System;
using System.IO;

try
{
    string inputPath = "samples/Montserrat-Regular.woff2";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/Montserrat-Regular.svg";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.SVG);
    }

    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to SVG at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
