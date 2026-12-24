using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

string inputPath = "samples/Montserrat-Regular.ttf";
string outputPath = "output/fontinfo.csv";

try
{
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TTF font.");
        Environment.ExitCode = 1;
        return;
    }

    var fileDef = fontDef.FileDefinitions[0];
    string className = ttfFont.GetType().Name;
    string csvLine = $"{className},{fileDef.FileExtension}";
    File.WriteAllText(outputPath, csvLine);

    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
