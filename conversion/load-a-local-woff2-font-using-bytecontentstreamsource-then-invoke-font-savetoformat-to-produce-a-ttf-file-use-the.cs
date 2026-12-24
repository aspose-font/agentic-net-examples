using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;

try
{
    // Input WOFF2 font
    string inputPath = "samples/Montserrat-Regular.woff2";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output TTF font
    string outputPath = "output/ConvertedFromWoff2.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load font bytes
    byte[] fontBytes = File.ReadAllBytes(inputPath);
    var streamSource = new ByteContentStreamSource(fontBytes);
    var fileDefinition = new FontFileDefinition("woff2", streamSource);
    var fontDefinition = new FontDefinition(FontType.TTF, fileDefinition);
    Font font = Font.Open(fontDefinition);

    // Convert and save as TTF
    using var outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.TTF);
    outStream.Flush();

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
