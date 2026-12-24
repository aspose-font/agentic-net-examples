using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.TtfTables;
using Aspose.Font.Ttf;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/FontFamilyReport.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Open the font
    var fontDef = new FontDefinition(FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Prepare report
    var report = new System.Text.StringBuilder();

    // FontFamily property
    string family = font.FontFamily;
    report.AppendLine($"FontFamily property: {(string.IsNullOrEmpty(family) ? "(absent)" : family)}");
    report.AppendLine();

    // Attempt to retrieve name records for FontFamily (NameId.FontFamily)
    var ttfFont = font as TtfFont;
    if (ttfFont != null)
    {
        var nameTable = ttfFont.TtfTables.NameTable;
        var records = nameTable.GetNameRecordsByNameId(TtfNameTable.NameId.FontFamily);
        if (records.Length > 0)
        {
            report.AppendLine("FontFamily name records:");
            foreach (var rec in records)
            {
                report.AppendLine($"  PlatformId: {rec.PlatformId}, PlatformSpecificId: {rec.PlatformSpecificId}, LanguageId: {rec.LanguageId}, String: {(rec.String ?? "(null)")}"); 
            }
        }
        else
        {
            report.AppendLine("No FontFamily name records found.");
        }
    }
    else
    {
        report.AppendLine("Font is not a TrueType font; name records unavailable.");
    }

    // Write report to file
    File.WriteAllText(outputPath, report.ToString());

    // Summary
    Console.WriteLine($"Processed font: {font.FontName}");
    Console.WriteLine($"Glyph count: {font.NumGlyphs}");
    Console.WriteLine($"Report written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
