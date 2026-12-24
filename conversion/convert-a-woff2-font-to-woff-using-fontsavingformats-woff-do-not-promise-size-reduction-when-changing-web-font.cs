using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;

try
{
    // Input and output paths (hard‑coded)
    string inputPath = "samples/Montserrat-Regular.woff2";
    string outputPath = "output/Montserrat-Regular.woff";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Open the WOFF2 font (treated as TTF with "woff2" extension)
    var fontDefinition = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDefinition);

    // Convert and save as WOFF
    using FileStream outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.WOFF);

    // Summary
    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
