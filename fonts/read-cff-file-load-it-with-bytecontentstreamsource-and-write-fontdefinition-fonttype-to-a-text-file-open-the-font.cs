using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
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

    // Load file bytes
    byte[] fontData = File.ReadAllBytes(inputPath);

    // Create stream source from bytes
    ByteContentStreamSource byteSource = new ByteContentStreamSource(fontData);

    // Create FontFileDefinition for CFF
    FontFileDefinition fileDef = new FontFileDefinition("cff", byteSource);

    // Create FontDefinition using FontType.CFF
    FontDefinition fontDef = new FontDefinition(FontType.CFF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Retrieve information
    FontType fontType = font.FontDefinition.FontType;
    string fileExtension = fileDef.FileExtension;

    // Write information to output file
    string content = $"FontType: {fontType}{Environment.NewLine}FileExtension: {fileExtension}";
    File.WriteAllText(outputPath, content);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs). FontType: {fontType}, FileExtension: {fileExtension}. Info saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
