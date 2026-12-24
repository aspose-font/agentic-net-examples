using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;

try
{
    // Hard‑coded input TTF font (used as a stand‑in for a Type1 font)
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Hard‑coded output WOFF2 path
    string outputPath = "output/Montserrat-Regular-to-woff2.woff2";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Open the font
    var fontDefinition = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDefinition);

    // Convert and save to WOFF2
    using FileStream outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.WOFF2);

    // Summary
    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
