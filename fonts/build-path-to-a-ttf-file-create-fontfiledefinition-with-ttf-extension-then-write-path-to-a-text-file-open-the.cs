using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fontinfo.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create FontFileDefinition with explicit "ttf" extension
    FontFileDefinition fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));

    // Create FontDefinition using the same parameters
    FontDefinition fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));

    // Open the font
    Font font = Font.Open(fontDef);

    // Retrieve information
    string fontName = font.FontName;
    int glyphCount = font.NumGlyphs;
    string fileExtension = fileDef.FileExtension;

    // Write the file extension to the output text file
    File.WriteAllText(outputPath, fileExtension);

    // Print summary
    Console.WriteLine($"Font: {fontName} ({glyphCount} glyphs). Extension written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
