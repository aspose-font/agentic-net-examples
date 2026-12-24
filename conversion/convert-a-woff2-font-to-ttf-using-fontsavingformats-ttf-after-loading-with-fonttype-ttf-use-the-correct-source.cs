using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.woff2";
    string outputPath = "output/Montserrat-Regular.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Open the WOFF2 font as a TTF font definition
    var fontDefinition = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath))
    );

    Font font = Font.Open(fontDefinition);

    // Save the font in TTF format
    using var outStream = File.Create(outputPath);
    font.SaveToFormat(outStream, FontSavingFormats.TTF);

    // Summary output
    Console.WriteLine($"Converted font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to TTF at \"{outputPath}\".");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
