using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

string inputPath = "samples/Montserrat-Regular.ttf";
string outputPath = "output/tables.json";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    Font font = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    TtfTableRepository repo = ttfFont.TtfTables;
    PropertyInfo[] props = typeof(TtfTableRepository).GetProperties(BindingFlags.Public | BindingFlags.Instance);
    var tableInfos = new List<object>();

    foreach (PropertyInfo prop in props)
    {
        object? value = prop.GetValue(repo);
        bool present = value != null;
        tableInfos.Add(new { Table = prop.Name, Present = present });
    }

    string json = JsonSerializer.Serialize(tableInfos, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) - tables saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
