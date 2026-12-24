using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fontinfo.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create FontFileDefinition and FontDefinition for the TTF font
    FontFileDefinition fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));
    FontDefinition fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));

    // Open the font using the FontDefinition
    Font font = Font.Open(fontDef);

    // Retrieve the file extension from the retained FontFileDefinition
    string fileExtension = fileDef.FileExtension;

    // Write FontType (and optionally other info) to CSV
    using (var writer = new StreamWriter(outputPath, false))
    {
        writer.WriteLine("FontFile,FontType,FileExtension");
        writer.WriteLine($"{Path.GetFileName(inputPath)},{fontDef.FontType},{fileExtension}");
    }

    // Summary output
    Console.WriteLine($"Font \"{font.FontName}\" ({font.NumGlyphs} glyphs) processed.");
    Console.WriteLine($"FontType: {fontDef.FontType}, FileExtension: {fileExtension}");
    Console.WriteLine($"CSV saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
