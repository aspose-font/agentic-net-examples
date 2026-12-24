using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    var fileInfo = new FileInfo(inputPath);
    var fontFileDef = new FontFileDefinition(fileInfo);
    var fontDef = new FontDefinition(FontType.TTF, fontFileDef);

    Font font = Font.Open(fontDef);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    string fileExtension = fontFileDef.FileExtension;

    string outputPath = "output/classname.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
    File.WriteAllText(outputPath, nameof(TtfFont));

    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs), extension: {fileExtension}, class name written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
