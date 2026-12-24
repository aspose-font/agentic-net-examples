using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    string inputPath = "samples/Montserrat-Regular.woff";
    string outputPath = "output/fontfamily.txt";

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);
    string family = font.FontFamily ?? "(none)";

    File.WriteAllText(outputPath, family);

    Console.WriteLine($"Font family: {family}");
    Console.WriteLine($"Saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
