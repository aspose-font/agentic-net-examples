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

    // Read font bytes and create a ByteContentStreamSource
    byte[] fontBytes = File.ReadAllBytes(inputPath);
    ByteContentStreamSource byteSource = new ByteContentStreamSource(fontBytes);

    // Create FontFileDefinition (specify the file extension)
    FontFileDefinition fileDef = new FontFileDefinition("ttf", byteSource);

    // Create FontDefinition using the FontFileDefinition
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Retrieve information
    string fontTypeStr = font.FontType.ToString();
    string fileExtension = fileDef.FileExtension;
    string fontName = font.FontName;
    int glyphCount = font.NumGlyphs;

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Write CSV file
    using (var writer = new StreamWriter(outputPath, false))
    {
        writer.WriteLine("FontName,FontType,FileExtension");
        writer.WriteLine($"{fontName},{fontTypeStr},{fileExtension}");
    }

    // Summary output
    Console.WriteLine($"{fontName} ({glyphCount} glyphs) -> {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
