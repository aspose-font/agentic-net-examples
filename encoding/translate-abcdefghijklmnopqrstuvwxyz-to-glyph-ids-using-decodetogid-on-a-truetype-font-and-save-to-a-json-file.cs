using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

string inputPath = "samples/Montserrat-Regular.ttf";
string outputPath = "output/glyphs.json";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    const string text = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    var glyphInfos = new List<GlyphInfo>(text.Length);

    foreach (char ch in text)
    {
        GlyphId gid = font.Encoding.DecodeToGid((uint)ch);
        glyphInfos.Add(new GlyphInfo
        {
            Character = ch,
            GlyphId = gid?.ToString() ?? "null"
        });
    }

    string json = JsonSerializer.Serialize(glyphInfos, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);

    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Processed {text.Length} characters, saved glyph IDs to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

class GlyphInfo
{
    public char Character { get; set; }
    public string GlyphId { get; set; } = string.Empty;
}
