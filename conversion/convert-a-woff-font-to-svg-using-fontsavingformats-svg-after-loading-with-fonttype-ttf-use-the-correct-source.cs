using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Input and output paths (hardcoded)
    string inputPath = "samples/Montserrat-Regular.woff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/Montserrat-Regular.svg";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the WOFF font (treated as TTF with "woff" extension)
    var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    // Convert and save to SVG
    using var outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.SVG);

    // Summary
    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
