using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Cff;
using Aspose.Font.Glyphs;

try
{
    // Input and output paths (hard‑coded)
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/font-metrics.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the CFF font using FileInfo
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition(new FileInfo(inputPath)));
    Font baseFont = Font.Open(fontDef);
    CffFont cffFont = baseFont as CffFont;
    if (cffFont == null)
    {
        Console.Error.WriteLine("Failed to load font as CffFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Characters to extract glyph metrics for
    char[] characters = new[] { 'A', 'V', 'W', 'Y', 'a', 'b' };
    var glyphInfos = new List<GlyphInfo>();

    foreach (char ch in characters)
    {
        uint unicode = ch;
        GlyphId gid = cffFont.Encoding.UnicodeToGid(unicode);
        if (gid != null)
        {
            double width = cffFont.Metrics.GetGlyphWidth(gid);
            glyphInfos.Add(new GlyphInfo
            {
                Char = ch.ToString(),
                GlyphId = gid.ToString(),
                Width = width
            });
        }
        else
        {
            // Glyph not present – skip but could be logged if needed
        }
    }

    // Kerning pairs to query
    var kerningPairs = new List<(char First, char Second)>
    {
        ('A', 'V'),
        ('A', 'W'),
        ('A', 'Y'),
        ('A', 'Z') // likely missing, should yield zero
    };

    var kerningInfos = new List<KerningInfo>();

    foreach (var pair in kerningPairs)
    {
        GlyphId gidFirst = cffFont.Encoding.UnicodeToGid(pair.First);
        GlyphId gidSecond = cffFont.Encoding.UnicodeToGid(pair.Second);

        double? value = null;
        if (gidFirst != null && gidSecond != null)
        {
            // GetKerningValue returns double; zero is a legitimate result
            value = cffFont.Metrics.GetKerningValue(gidFirst, gidSecond);
        }

        kerningInfos.Add(new KerningInfo
        {
            First = pair.First.ToString(),
            Second = pair.Second.ToString(),
            Value = value
        });
    }

    // Assemble result object
    var result = new FontMetricsInfo
    {
        FontName = cffFont.FontName,
        NumGlyphs = cffFont.NumGlyphs,
        Glyphs = glyphInfos,
        KerningPairs = kerningInfos,
        OutputPath = outputPath
    };

    // Serialize to JSON
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(result, jsonOptions);
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"Processed font \"{cffFont.FontName}\" ({cffFont.NumGlyphs} glyphs). Output written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

// Helper classes for JSON serialization
class FontMetricsInfo
{
    public string FontName { get; set; } = "";
    public int NumGlyphs { get; set; }
    public List<GlyphInfo> Glyphs { get; set; } = new();
    public List<KerningInfo> KerningPairs { get; set; } = new();
    public string OutputPath { get; set; } = "";
}

class GlyphInfo
{
    public string Char { get; set; } = "";
    public string GlyphId { get; set; } = "";
    public double Width { get; set; }
}

class KerningInfo
{
    public string First { get; set; } = "";
    public string Second { get; set; } = "";
    public double? Value { get; set; }
}
