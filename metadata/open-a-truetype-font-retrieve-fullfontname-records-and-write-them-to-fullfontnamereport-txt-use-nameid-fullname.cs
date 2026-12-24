using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

string inputPath = "samples/Montserrat-Regular.ttf";
string outputPath = "output/FullFontNameReport.txt";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

try
{
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    var nameTable = ttfFont.TtfTables.NameTable;
    string fullName = nameTable.GetNameById(TtfNameTable.NameId.FullName);

    using (var writer = new StreamWriter(outputPath, false))
    {
        if (string.IsNullOrEmpty(fullName))
            writer.WriteLine("FullName record not found.");
        else
            writer.WriteLine(fullName);
    }

    Console.WriteLine($"Font '{font.FontName}' processed. FullName written to {outputPath}.");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
