using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    Font font = Font.Open(FontType.CFF, inputPath);

    string text = "abcdefghijklmnopqrstuvwxyz";
    var mapping = new Dictionary<char, string>();

    foreach (char ch in text)
    {
        uint code = ch;
        var gid = font.Encoding.DecodeToGid(code);
        string gidStr = gid?.ToString() ?? "null";
        mapping[ch] = gidStr;
    }

    string outputPath = "output/glyphs.json";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(mapping, jsonOptions);
    File.WriteAllText(outputPath, json);

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - glyph mapping saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
