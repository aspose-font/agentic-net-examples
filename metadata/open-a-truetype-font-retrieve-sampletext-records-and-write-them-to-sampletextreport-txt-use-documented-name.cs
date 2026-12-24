using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.TtfTables;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/SampleTextReport.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Access the name table (cast to dynamic to avoid missing compile-time type)
    dynamic dynamicFont = font;
    TtfNameTable nameTable = dynamicFont.TtfTables.NameTable;

    // Retrieve SampleText records (NameId.SampleText = 19)
    var sampleTextRecords = nameTable.GetNameRecordsByNameId(TtfNameTable.NameId.SampleText);

    using (var writer = new StreamWriter(outputPath))
    {
        if (sampleTextRecords.Length == 0)
        {
            writer.WriteLine("No SampleText records found.");
        }
        else
        {
            foreach (var record in sampleTextRecords)
            {
                writer.WriteLine($"PlatformId: {record.PlatformId}, PlatformSpecificId: {record.PlatformSpecificId}, LanguageId: {record.LanguageId}");
                writer.WriteLine($"Text: {record.String}");
                writer.WriteLine();
            }
        }
    }

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - SampleText report written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
