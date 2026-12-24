using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input and output paths (hardcoded)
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
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create FontFileDefinition for the CFF file
    FontFileDefinition fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));

    // Create FontDefinition with FontType.CFF
    FontDefinition fontDef = new FontDefinition(FontType.CFF, fileDef);

    // Open the font using the definition
    Font font = Font.Open(fontDef);

    // Retrieve the FontType from the definition
    FontType fontType = fontDef.FontType;

    // Write the FontType to the output text file
    File.WriteAllText(outputPath, fontType.ToString());

    // Optional: also read the file extension from the retained FontFileDefinition
    string fileExtension = fileDef.FileExtension;

    // Print a short summary
    Console.WriteLine($"Font opened: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"FontType ({fontType}) written to: {outputPath}");
    Console.WriteLine($"Original file extension: {fileExtension}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
