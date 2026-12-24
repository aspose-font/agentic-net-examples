using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/Montserrat-Regular.cff";
if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

string outputPath = "output/fontfamily.txt";
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);
    string family = font.FontFamily ?? "(none)";

    File.WriteAllText(outputPath, family);

    Console.WriteLine($"Font family: {family}");
    Console.WriteLine($"Output written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
