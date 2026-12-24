using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/capheight.json";

    // Input file existence check
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve OS/2 table and cap height
    dynamic dynFont = font;
    var os2Table = dynFont.TtfTables?.Os2Table;
    short? capHeight = null;
    if (os2Table != null)
    {
        capHeight = os2Table.SCapHeight;
    }

    // Prepare JSON
    var jsonObj = new { CapHeight = capHeight };
    string json = JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions { WriteIndented = true });

    // Write JSON to file
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Font: {font.FontName}, CapHeight: {(capHeight.HasValue ? capHeight.Value.ToString() : "N/A")}, JSON written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
