using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string dateFolder = DateTime.Now.ToString("yyyy-MM-dd");
    string outputDir = Path.Combine("output", dateFolder);
    string outputPath = Path.Combine(outputDir, "Montserrat-Regular.ttf");

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Open CFF font
    var fontDefinition = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    // Convert to TTF
    Font ttfFont = font.Convert(FontType.TTF);

    // Save the converted TTF font
    ttfFont.Save(outputPath);

    // Summary
    Console.WriteLine($"Converted '{font.FontName}' ({font.NumGlyphs} glyphs) to TTF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
