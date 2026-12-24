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

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Read font bytes
    byte[] fontBytes = File.ReadAllBytes(inputPath);

    // Create stream source from bytes
    ByteContentStreamSource streamSource = new ByteContentStreamSource(fontBytes);

    // Determine file extension without leading dot
    string fileExtension = Path.GetExtension(inputPath);
    if (fileExtension.StartsWith('.'))
        fileExtension = fileExtension.Substring(1);

    // Create FontFileDefinition
    FontFileDefinition fileDef = new FontFileDefinition(fileExtension, streamSource);

    // Create FontDefinition for CFF font
    FontDefinition fontDef = new FontDefinition(FontType.CFF, fileDef);

    // Open the font using FontDefinition
    Font font = Font.Open(fontDef);

    // Retrieve FontType from FontDefinition
    FontType fontType = font.FontDefinition.FontType;

    // Retrieve the original file extension from FontFileDefinition
    string originalExtension = fileDef.FileExtension;

    // Write results to output file
    using (StreamWriter writer = new StreamWriter(outputPath, false))
    {
        writer.WriteLine($"FontType: {fontType}");
        writer.WriteLine($"FileExtension: {originalExtension}");
    }

    // Summary output
    Console.WriteLine($"Processed font '{font.FontName}'. FontType={fontType}, FileExtension={originalExtension}. Output written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
