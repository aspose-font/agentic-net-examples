using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/PreferredFamilyReport.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font using the verified loading pattern
    var fd = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fd);

    // Cast to TtfFont to access TTF specific tables
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Access the 'name' table
    TtfNameTable nameTable = ttfFont.TtfTables.NameTable;

    // Retrieve PreferredFamily name records (NameId.FontFamily)
    var records = nameTable.GetNameRecordsByNameId(TtfNameTable.NameId.FontFamily);

    // Prepare report lines
    var lines = new System.Collections.Generic.List<string>();
    if (records.Length == 0)
    {
        lines.Add("No PreferredFamily name records found.");
    }
    else
    {
        foreach (var record in records)
        {
            string line = $"PlatformId: {record.PlatformId}, PlatformSpecificId: {record.PlatformSpecificId}, LanguageId: {record.LanguageId}, Name: {record.String}";
            lines.Add(line);
        }
    }

    // Write report to file
    File.WriteAllLines(outputPath, lines);

    // Summary output
    Console.WriteLine($"PreferredFamily names written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
