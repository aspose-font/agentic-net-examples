using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.woff2";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/Resaved-Montserrat-Regular.woff2";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Open the WOFF2 font
    var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    // Save it back as WOFF2
    using FileStream outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.WOFF2);

    // Summary
    Console.WriteLine($"Resaved font: {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
