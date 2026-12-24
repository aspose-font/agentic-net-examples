using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/UpdatedFont.ttf";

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
        ttfFont.TtfTables.NameTable.AddName(
            TtfNameTable.NameId.Description,
            TtfNameTable.PlatformId.Unicode,
            0,
            0,
            "Updated description");
    }
    else
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    font.Save(outputPath);

    Console.WriteLine($"Font '{font.FontName}' ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
