using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fontfamily.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load font data into a byte array
    byte[] fontData = File.ReadAllBytes(inputPath);

    // Create a stream source from the byte array
    ByteContentStreamSource streamSource = new ByteContentStreamSource(fontData);

    // Define the font file with extension 'ttf'
    FontFileDefinition fileDef = new FontFileDefinition("ttf", streamSource);

    // Create a FontDefinition for a TTF font
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Retrieve the FontFamily (may be null)
    string family = font.FontFamily ?? "(none)";

    // Write the FontFamily to the output text file
    File.WriteAllText(outputPath, family);

    // Print summary
    Console.WriteLine($"FontFamily: {family}");
    Console.WriteLine($"Saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
