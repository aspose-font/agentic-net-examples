using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/Montserrat-Regular.cff";
string outputPath = "output/fontinfo.csv";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

try
{
    // Create FontFileDefinition and FontDefinition for the CFF font
    FontFileDefinition fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));
    FontDefinition fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));

    // Open the font using the definition
    Font font = Font.Open(fontDef);

    // Retrieve required information
    FontType fontType = fontDef.FontType;
    string fileExtension = fileDef.FileExtension;

    // Write CSV file
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine("FontType,FileExtension");
        writer.WriteLine($"{fontType},{fileExtension}");
    }

    // Summary output
    Console.WriteLine($"Loaded font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"FontType: {fontType}, FileExtension: {fileExtension}");
    Console.WriteLine($"CSV written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
