using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.woff";
    string outputPath = "output/name_table.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Open the font
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access name table
    if (font is not TtfFont ttfFont)
    {
        Console.Error.WriteLine("The specified font is not a TrueType/WOFF font.");
        Environment.ExitCode = 1;
        return;
    }

    // Get the name table
    TtfNameTable nameTable = ttfFont.TtfTables.NameTable;

    // Build output content
    var sb = new StringBuilder();
    sb.AppendLine($"Font Name: {font.FontName}");
    sb.AppendLine($"Number of Glyphs: {font.NumGlyphs}");
    sb.AppendLine("Name Table Records:");

    foreach (TtfNameTable.NameId nameId in Enum.GetValues(typeof(TtfNameTable.NameId)))
    {
        string name = nameTable.GetNameById(nameId);
        if (string.IsNullOrEmpty(name))
        {
            name = "(not present)";
        }
        sb.AppendLine($"{nameId}: {name}");
    }

    // Write to output file
    File.WriteAllText(outputPath, sb.ToString());

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - name table exported to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
