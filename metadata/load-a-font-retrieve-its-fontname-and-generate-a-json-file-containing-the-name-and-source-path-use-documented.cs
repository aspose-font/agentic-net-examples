using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/fontinfo.json";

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
    var fontDef = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve font name (may be null)
    string fontName = font.FontName ?? "(null)";

    // Create JSON content
    var info = new
    {
        FontName = fontName,
        SourcePath = inputPath
    };
    string json = JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true });

    // Write JSON to file
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Font '{fontName}' info saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
