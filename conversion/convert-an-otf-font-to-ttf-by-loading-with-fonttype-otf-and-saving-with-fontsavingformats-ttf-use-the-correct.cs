using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.otf";
    string outputPath = "output/Montserrat-Regular-converted.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    string? outputDir = Path.GetDirectoryName(outputPath);
    if (outputDir != null)
    {
        Directory.CreateDirectory(outputDir);
    }

    // Load OTF font
    var fontDefinition = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    // Convert to TTF
    Font convertedFont = font.Convert(FontType.TTF);

    // Save converted font using SaveToFormat with explicit format
    using (FileStream outStream = File.Create(outputPath))
    {
        convertedFont.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary output
    Console.WriteLine($"Converted \"{font.FontName}\" ({font.NumGlyphs} glyphs) to TTF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
