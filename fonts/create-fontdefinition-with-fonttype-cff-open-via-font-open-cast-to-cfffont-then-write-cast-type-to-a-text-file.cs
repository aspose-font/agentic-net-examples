using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Cff;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/cff_cast.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Create FontFileDefinition for the CFF file
    FontFileDefinition fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));

    // Create FontDefinition with FontType.CFF
    FontDefinition fontDef = new FontDefinition(FontType.CFF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Cast to CffFont
    CffFont cffFont = font as CffFont;
    string castType = cffFont != null ? cffFont.GetType().Name : "NotCffFont";

    // Retrieve the file extension from the FontFileDefinition
    string extension = fileDef.FileExtension;

    // Write results to the output file
    File.WriteAllText(outputPath, $"CastType: {castType}{Environment.NewLine}FileExtension: {extension}");

    // Summary output
    Console.WriteLine($"Font '{font.FontName}' ({font.NumGlyphs} glyphs) opened. Cast type: {castType}, extension: {extension}. Output written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
