using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/report.txt";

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
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Determine GlyphIdType
    GlyphIdType idType = font.GlyphIdType;
    string idTypeDescription = idType.ToString();

    // Gather basic font info
    string fontName = font.FontName;
    int glyphCount = font.NumGlyphs;

    // Check for a known glyph (e.g., 'A')
    GlyphId gidA = font.Encoding.UnicodeToGid('A');
    bool hasAGlyph = gidA != null && font.GetGlyphById(gidA) != null;

    // Check for a likely missing glyph (e.g., 😀 U+1F600)
    uint smileyCode = 0x1F600;
    GlyphId gidSmiley = font.Encoding.UnicodeToGid(smileyCode);
    bool hasSmileyGlyph = gidSmiley != null && font.GetGlyphById(gidSmiley) != null;

    // Build report content
    var report = new StringWriter();
    report.WriteLine($"Font Name: {fontName}");
    report.WriteLine($"Number of Glyphs: {glyphCount}");
    report.WriteLine($"GlyphIdType: {idTypeDescription}");
    report.WriteLine($"Contains glyph for 'A': {hasAGlyph}");
    report.WriteLine($"Contains glyph for U+1F600 (😀): {hasSmileyGlyph}");

    // Write report to file
    File.WriteAllText(outputPath, report.ToString());

    // Summary output
    Console.WriteLine($"Processed font \"{fontName}\" ({glyphCount} glyphs). GlyphIdType={idTypeDescription}. Report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
