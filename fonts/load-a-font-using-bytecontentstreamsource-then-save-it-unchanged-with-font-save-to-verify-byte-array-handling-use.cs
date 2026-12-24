using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/Montserrat-Regular_copy.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Read font data into a byte array
    byte[] fontData = File.ReadAllBytes(inputPath);

    // Create a ByteContentStreamSource from the byte array
    ByteContentStreamSource byteSource = new ByteContentStreamSource(fontData);

    // Define the font using FontDefinition (TTF, "ttf", stream source)
    FontDefinition fontDef = new FontDefinition(FontType.TTF, "ttf", byteSource);

    // Open the font
    Font font = Font.Open(fontDef);

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Save the font unchanged
    font.Save(outputPath);

    // Print summary
    Console.WriteLine($"Loaded font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Saved copy to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
