using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    const string inputPath = "samples/Montserrat-Regular.ttf";
    const string outputPath = "output/NamesReport.txt";

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    var fd = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fd);

    if (font is TtfFont ttfFont)
    {
        var nameTable = ttfFont.TtfTables.NameTable;
        var records = nameTable.GetAllNameRecords();

        using var writer = new StreamWriter(outputPath);
        foreach (var rec in records)
        {
            writer.WriteLine($"PlatformId: {rec.PlatformId}, PlatformSpecificId: {rec.PlatformSpecificId}, LanguageId: {rec.LanguageId}, NameId: {rec.NameId}, String: {rec.String}");
        }

        Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs). Name records saved to {outputPath}");
    }
    else
    {
        Console.Error.WriteLine("The opened font is not a TrueType font.");
        Environment.ExitCode = 1;
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
