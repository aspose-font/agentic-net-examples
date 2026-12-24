using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/postscript_names.json";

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
    var fontDef = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve PostscriptNames
    MultiLanguageString psNames = font.PostscriptNames;
    int[] languageIds = psNames.GetAllLanguageIds();
    string[] strings = psNames.GetAllStrings();

    var records = new object[languageIds.Length];
    for (int i = 0; i < languageIds.Length; i++)
    {
        records[i] = new
        {
            languageId = languageIds[i],
            name = strings[i]
        };
    }

    // Serialize to JSON
    string json = JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    // Summary
    Console.WriteLine($"Font \"{font.FontName}\" PostScript names written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
