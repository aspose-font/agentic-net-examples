using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Paths
    string cffInputPath = "samples/Montserrat-Regular.cff";
    string ttfInputPath = "samples/Montserrat-Regular.ttf";
    string glyphCountOutputPath = "output/glyphcount.txt";
    string glyphInfoOutputPath = "output/glyphs.txt";

    // Verify input files
    if (!File.Exists(cffInputPath))
    {
        Console.Error.WriteLine($"File not found: {cffInputPath}");
        Environment.ExitCode = 1;
        return;
    }
    if (!File.Exists(ttfInputPath))
    {
        Console.Error.WriteLine($"File not found: {ttfInputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directories exist
    Directory.CreateDirectory(Path.GetDirectoryName(glyphCountOutputPath)!);
    Directory.CreateDirectory(Path.GetDirectoryName(glyphInfoOutputPath)!);

    // ---------- Part 1: Read glyph count from CFF font ----------
    var cffDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(cffInputPath)));
    Font cffFont = Font.Open(cffDef);
    int cffGlyphCount = cffFont.NumGlyphs;
    File.WriteAllText(glyphCountOutputPath, cffGlyphCount.ToString());
    Console.WriteLine($"CFF font glyph count: {cffGlyphCount} (written to {glyphCountOutputPath})");

    // ---------- Part 2: Load a TTF font, handle missing glyphs, output plain values ----------
    Font ttfFont = Font.Open(FontType.TTF, ttfInputPath);
    string sampleText = "Hello, World!";
    GlyphId[] glyphIds = ttfFont.GetGlyphsForText(sampleText);

    // Detect missing glyphs
    if (glyphIds.Length < sampleText.Length)
    {
        Console.Error.WriteLine("Warning: Some characters in the sample text could not be mapped to glyphs.");
    }

    using (var writer = new StreamWriter(glyphInfoOutputPath))
    {
        writer.WriteLine($"Font: {ttfFont.FontName}");
        writer.WriteLine($"Sample text: \"{sampleText}\"");
        writer.WriteLine("GlyphId\tUnicode");
        for (int i = 0; i < glyphIds.Length; i++)
        {
            GlyphId gid = glyphIds[i];
            uint unicode = ttfFont.Encoding.GidToUnicode(gid);
            writer.WriteLine($"{gid}\tU+{unicode:X4}");
        }
    }

    Console.WriteLine($"Glyph information written to {glyphInfoOutputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
