using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/Montserrat-Regular.woff";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the first font from the TTC collection (simulated with a single TTF file)
    var fontFileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition[] { fontFileDef });
    Font font = Font.Open(fontDef);

    // Save as WOFF
    using var outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.WOFF);
    outStream.Flush();

    // Summary
    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
