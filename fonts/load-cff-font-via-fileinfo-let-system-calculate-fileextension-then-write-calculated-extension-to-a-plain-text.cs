using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    var fileInfo = new FileInfo(inputPath);
    var fontFileDef = new FontFileDefinition(fileInfo);
    var fontDef = new FontDefinition(FontType.CFF, fontFileDef);
    Font font = Font.Open(fontDef);

    string extension = fontFileDef.FileExtension;

    string outputPath = "output/fontExtension.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
    File.WriteAllText(outputPath, extension);

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Extension written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
