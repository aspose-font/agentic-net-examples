using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/Montserrat-Regular-copy.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the font using FileInfo path
    var fileInfo = new FileInfo(inputPath);
    var fileDef = new FontFileDefinition(fileInfo);
    var fontDef = new FontDefinition(FontType.TTF, fileDef);
    Font font = Font.Open(fontDef);

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Save the font unchanged
    font.Save(outputPath);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
