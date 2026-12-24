using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Hard‑coded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/name_table.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font (TrueType format)
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access the name table
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font and cannot be processed.");
        Environment.ExitCode = 1;
        return;
    }

    // Access the name table
    TtfNameTable nameTable = ttfFont.TtfTables.NameTable;
    var allRecords = nameTable.GetAllNameRecords();

    // Write name records to the output text file
    using (var writer = new StreamWriter(outputPath))
    {
        foreach (var record in allRecords)
        {
            string value = nameTable.GetNameById((TtfNameTable.NameId)record.NameId);
            writer.WriteLine($"NameId: {record.NameId}, PlatformId: {record.PlatformId}, LanguageId: {record.LanguageId}, Value: {value}");
        }
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Exported {allRecords.Length} name records to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
