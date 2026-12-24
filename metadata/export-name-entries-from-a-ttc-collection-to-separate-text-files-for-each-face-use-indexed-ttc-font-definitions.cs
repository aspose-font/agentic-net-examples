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
    // Hardcoded input font paths
    string[] inputPaths = new string[]
    {
        "samples/Montserrat-Bold.ttf",
        "samples/Montserrat-Regular.cff",
        "samples/Montserrat-Regular.otf",
        "samples/Montserrat-Regular.ttf",
        "samples/Montserrat-Regular.woff",
        "samples/Montserrat-Regular.woff2",
        "samples/SourceCodePro-Regular.otf"
    };

    foreach (var inputPath in inputPaths)
    {
        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Determine FontType based on extension
        FontType fontType = inputPath.EndsWith(".cff", StringComparison.OrdinalIgnoreCase)
            ? FontType.CFF
            : FontType.TTF;

        // Open the font
        Font font = Font.Open(fontType, new FileSystemStreamSource(inputPath));

        // Attempt to cast to TtfFont to access the name table
        if (font is not TtfFont ttfFont)
        {
            Console.Error.WriteLine($"Skipping file (not a TrueType/OpenType font): {inputPath}");
            continue;
        }

        // Get the name table
        TtfNameTable nameTable = ttfFont.TtfTables.NameTable;

        // Retrieve all name records
        var records = nameTable.GetAllNameRecords();

        // Prepare output path
        string baseName = Path.GetFileNameWithoutExtension(inputPath);
        string outputPath = Path.Combine("output", $"{baseName}_names.txt");

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

        // Write records to output file
        using (var writer = new StreamWriter(outputPath))
        {
            foreach (var record in records)
            {
                string line = $"NameId: {record.NameId}, PlatformId: {record.PlatformId}, " +
                              $"PlatformSpecificId: {record.PlatformSpecificId}, LanguageId: {record.LanguageId}, " +
                              $"String: {record.String}";
                writer.WriteLine(line);
            }
        }

        // Summary
        Console.WriteLine($"Exported {records.Length} name records from \"{font.FontName}\" to \"{outputPath}\".");
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
