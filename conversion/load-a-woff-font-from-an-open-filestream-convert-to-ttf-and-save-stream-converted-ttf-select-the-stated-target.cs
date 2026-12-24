using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.woff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/stream_converted.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Open the WOFF font
    var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    // Convert and save to TTF using explicit format
    using var outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.TTF);

    // Summary
    Console.WriteLine($"Converted font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to TTF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
