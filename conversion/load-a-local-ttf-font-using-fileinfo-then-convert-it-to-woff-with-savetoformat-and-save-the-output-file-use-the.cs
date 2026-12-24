using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input TTF font
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output WOFF font
    string outputPath = "output/Montserrat-Regular.woff";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load font using FileInfo
    var fontFileInfo = new FileInfo(inputPath);
    var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition(fontFileInfo));
    var font = Font.Open(fontDefinition);

    // Convert and save to WOFF
    using var outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.WOFF);
    outStream.Flush();

    // Summary
    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to WOFF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
