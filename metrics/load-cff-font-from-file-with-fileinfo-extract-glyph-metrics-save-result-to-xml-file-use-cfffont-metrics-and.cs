using System;
using System.IO;
using System.Collections.Generic;
using System.Xml.Serialization;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Cff;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/fontMetrics.xml";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load CFF font using FileInfo
    var fontFileDef = new FontFileDefinition(new FileInfo(inputPath));
    var fontDef = new FontDefinition(FontType.CFF, fontFileDef);
    Font baseFont = Font.Open(fontDef);
    var cffFont = (CffFont)baseFont;

    // Cast encoding and metrics to CFF specific types
    var encoding = (CffEncoding)cffFont.Encoding;
    var metrics = (CffFontMetrics)cffFont.Metrics;

    // Characters to extract metrics for
    char[] characters = new char[] { 'A', 'V', 'C', 'G', 'a', 'b' };
    var glyphInfos = new List<GlyphInfo>();

    foreach (char ch in characters)
    {
        GlyphId gid = encoding.UnicodeToGid((uint)ch);
        if (gid == null)
            continue; // missing glyph, skip

        double width = metrics.GetGlyphWidth(gid);
        glyphInfos.Add(new GlyphInfo
        {
            Character = ch,
            GlyphId = gid.ToString(),
            Width = width
        });
    }

    // Kerning pairs to query
    var kerningPairs = new (char first, char second)[]
    {
        ('A','V'), ('A','C'), ('V','A')
    };
    var kerningInfos = new List<KerningInfo>();

    foreach (var pair in kerningPairs)
    {
        GlyphId gid1 = encoding.UnicodeToGid((uint)pair.first);
        GlyphId gid2 = encoding.UnicodeToGid((uint)pair.second);
        if (gid1 == null || gid2 == null)
            continue; // skip if any glyph missing

        double kerning = cffFont.Metrics.GetKerningValue(gid1, gid2);
        kerningInfos.Add(new KerningInfo
        {
            First = pair.first,
            Second = pair.second,
            Value = kerning
        });
    }

    // Prepare data container
    var fontMetricsInfo = new FontMetricsInfo
    {
        FontName = cffFont.FontName,
        NumGlyphs = cffFont.NumGlyphs,
        Glyphs = glyphInfos,
        Kernings = kerningInfos
    };

    // Serialize to XML
    var serializer = new XmlSerializer(typeof(FontMetricsInfo));
    using (var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
    {
        serializer.Serialize(stream, fontMetricsInfo);
    }

    // Summary output
    Console.WriteLine($"Processed font \"{cffFont.FontName}\" ({cffFont.NumGlyphs} glyphs). Metrics saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

// POCO classes for XML serialization
public class FontMetricsInfo
{
    public string FontName { get; set; }
    public int NumGlyphs { get; set; }
    public List<GlyphInfo> Glyphs { get; set; }
    public List<KerningInfo> Kernings { get; set; }
}

public class GlyphInfo
{
    public char Character { get; set; }
    public string GlyphId { get; set; }
    public double Width { get; set; }
}

public class KerningInfo
{
    public char First { get; set; }
    public char Second { get; set; }
    public double Value { get; set; }
}
