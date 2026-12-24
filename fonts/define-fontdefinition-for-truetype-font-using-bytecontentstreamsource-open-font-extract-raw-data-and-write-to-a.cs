using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/CopyOfMontserrat-Regular.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Read original font bytes
    byte[] fontBytes = File.ReadAllBytes(inputPath);

    // Create ByteContentStreamSource from the byte array
    ByteContentStreamSource byteSource = new ByteContentStreamSource(fontBytes);

    // Define FontFileDefinition (extension "ttf" for TrueType)
    FontFileDefinition fileDef = new FontFileDefinition("ttf", byteSource);

    // Create FontDefinition for TrueType font
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);

    // Open the font using Aspose.Font
    Font font = Font.Open(fontDef);

    // Write the raw font data to the output file
    File.WriteAllBytes(outputPath, fontBytes);

    // Print short summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
