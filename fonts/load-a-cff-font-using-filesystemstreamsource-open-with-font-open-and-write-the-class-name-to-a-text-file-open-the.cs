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

    FontFileDefinition fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));
    FontDefinition fontDef = new FontDefinition(FontType.CFF, fileDef);
    Font font = Font.Open(fontDef);

    string className = font.GetType().FullName ?? font.GetType().Name;

    string outputPath = "output/classname.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    File.WriteAllText(outputPath, className);

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs), extension: {fileDef.FileExtension}, class: {className}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
