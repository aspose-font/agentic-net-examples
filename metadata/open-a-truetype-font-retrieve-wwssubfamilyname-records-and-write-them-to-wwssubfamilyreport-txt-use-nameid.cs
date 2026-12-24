using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/WWSSubfamilyReport.txt";

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    var nameTable = ttfFont.TtfTables.NameTable;
    var records = nameTable.GetNameRecordsByNameId(TtfNameTable.NameId.WwsSubfamilyName);

    using (var writer = new StreamWriter(outputPath, false))
    {
        if (records.Length == 0)
        {
            writer.WriteLine("No WWS Subfamily Name records found.");
        }
        else
        {
            foreach (var rec in records)
            {
                writer.WriteLine(rec.String);
            }
        }
    }

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - WWS Subfamily records: {records.Length}, written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
