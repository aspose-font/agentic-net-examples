using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Input and output paths (hardcoded)
    string inputPath = "samples/Montserrat-Regular.woff";
    string outputPath = "output/defined_woff.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create FontDefinition for a WOFF source, specifying FontType.TTF
    var fontDefinition = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
    );

    // Open the font
    Font font = Font.Open(fontDefinition);

    // Save the font as TTF using SaveToFormat
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
