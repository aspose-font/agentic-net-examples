using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/WWSFamilyReport.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Open the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The selected font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve WWSFamilyName records
    var nameTable = ttfFont.TtfTables.NameTable;
    var records = nameTable.GetNameRecordsByNameId(TtfNameTable.NameId.WwsFamilyName);

    // Write report
    using (var writer = new StreamWriter(outputPath, false))
    {
        if (records.Length == 0)
        {
            writer.WriteLine("No WWSFamilyName records found.");
        }
        else
        {
            foreach (var rec in records)
            {
                writer.WriteLine(rec.String);
            }
        }
    }

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - WWSFamilyName records: {records.Length}. Report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
