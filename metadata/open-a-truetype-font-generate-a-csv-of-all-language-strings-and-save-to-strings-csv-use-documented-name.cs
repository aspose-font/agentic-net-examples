using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/Strings.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access name table
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType/OpenType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Access the name table
    TtfNameTable nameTable = ttfFont.TtfTables.NameTable;
    var allRecords = nameTable.GetAllNameRecords();

    // Prepare CSV writing
    using (var writer = new StreamWriter(outputPath))
    {
        // Header
        writer.WriteLine("NameId,LanguageId,String");

        var processedIds = new System.Collections.Generic.HashSet<ushort>();

        foreach (var record in allRecords)
        {
            ushort nameIdValue = record.NameId;
            if (processedIds.Contains(nameIdValue))
                continue; // avoid duplicate processing

            processedIds.Add(nameIdValue);

            // Convert to enum if possible
            TtfNameTable.NameId nameIdEnum = (TtfNameTable.NameId)nameIdValue;

            // Get multilingual strings for this NameId
            MultiLanguageString mlString = nameTable.GetMultiLanguageNameById(nameIdEnum);

            if (mlString == null || mlString.IsEmpty)
            {
                // Write a line indicating missing value
                writer.WriteLine($"{nameIdValue},,");
                continue;
            }

            int[] languageIds = mlString.GetAllLanguageIds();
            foreach (int langId in languageIds)
            {
                string text = mlString.GetStringForLanguageId(langId) ?? "";
                // Escape double quotes in CSV
                string escaped = text.Replace("\"", "\"\"");
                writer.WriteLine($"{nameIdValue},{langId},\"{escaped}\"");
            }
        }
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - name table exported to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
