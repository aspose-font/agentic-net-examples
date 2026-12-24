using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/fonttype.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Read the .cff file into a byte array
    byte[] fontData = File.ReadAllBytes(inputPath);

    // Create a ByteContentStreamSource from the byte array
    var streamSource = new ByteContentStreamSource(fontData);

    // Create a FontFileDefinition with the appropriate extension
    var fileDef = new FontFileDefinition("cff", streamSource);

    // Create a FontDefinition for a CFF font
    var fontDef = new FontDefinition(FontType.CFF, fileDef);

    // Open the font using the FontDefinition
    Font font = Font.Open(fontDef);

    // Retrieve the font type
    FontType fontType = font.FontType;

    // Ensure the output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Write the font type to the output text file
    File.WriteAllText(outputPath, fontType.ToString());

    // Print a short summary
    Console.WriteLine($"Loaded font: {font.FontName} ({font.NumGlyphs} glyphs), Type: {fontType}, Extension: {fileDef.FileExtension}");
    Console.WriteLine($"Font type written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
