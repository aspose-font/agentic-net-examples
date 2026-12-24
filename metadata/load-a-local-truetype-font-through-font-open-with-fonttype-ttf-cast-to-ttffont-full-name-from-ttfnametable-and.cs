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
    string outputPath = "output/font-info.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

    // Load the TrueType font
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font baseFont = Font.Open(fontDef);
    TtfFont ttfFont = baseFont as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast the loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Access the name table (optional)
    TtfNameTable nameTable = ttfFont.TtfTables?.NameTable;

    // Gather font information
    var infoLines = new System.Collections.Generic.List<string>
    {
        $"Font Name: {ttfFont.FontName}",
        $"Family: {ttfFont.FontFamily}",
        $"Style: {ttfFont.Style}",
        $"Glyph Count: {ttfFont.NumGlyphs}",
        $"Font Type: {ttfFont.FontType}"
    };

    // Optional name table details
    if (nameTable != null)
    {
        // The NameTable API does not expose direct getters for records in this context,
        // so we report its presence.
        infoLines.Add("Name Table: present");
    }
    else
    {
        infoLines.Add("Name Table: not available");
    }

    // Write information to the output text file
    File.WriteAllLines(outputPath, infoLines);

    // Summary output
    Console.WriteLine($"Font information saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
