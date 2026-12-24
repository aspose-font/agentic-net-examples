using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input CFF font file
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output text file that will contain the file extension
    string outputPath = "output/fileExtension.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Create FontFileDefinition with "cff" extension and a FileSystemStreamSource
    FontFileDefinition fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));

    // Create FontDefinition using the FontFileDefinition
    FontDefinition fontDef = new FontDefinition(FontType.CFF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Write the FileExtension from the retained FontFileDefinition to the output file
    File.WriteAllText(outputPath, fileDef.FileExtension);

    // Print a short summary
    Console.WriteLine($"Font opened: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"FileExtension written: {fileDef.FileExtension}");
    Console.WriteLine($"Output written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
