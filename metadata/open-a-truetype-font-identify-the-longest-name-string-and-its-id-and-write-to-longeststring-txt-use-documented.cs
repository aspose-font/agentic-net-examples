using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

string inputPath = "samples/Montserrat-Regular.ttf";
string outputPath = "output/LongestString.txt";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    var fd = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fd);
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    var nameTable = ttfFont.TtfTables.NameTable;
    var records = nameTable.GetAllNameRecords();

    string longestString = "";
    ushort longestNameId = 0;

    foreach (var rec in records)
    {
        string str = rec.String ?? "";
        if (str.Length > longestString.Length)
        {
            longestString = str;
            longestNameId = (ushort)rec.NameId;
        }
    }

    File.WriteAllText(outputPath, longestString);

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Longest name ID: {longestNameId}, value: \"{longestString}\" saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
