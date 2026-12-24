using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.woff2";
    string outputPath = "output/LatinSymbols.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the WOFF2 font using the verified pattern
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Prepare detection list
    var lines = new System.Collections.Generic.List<string>();

    // Determine the .notdef glyph (Unicode 0)
    GlyphId notdefGlyph = font.Encoding.UnicodeToGid(0);

    // Latin Unicode ranges (Basic Latin, Latin-1 Supplement, Latin Extended-A, Latin Extended-B)
    var ranges = new (int start, int end)[]
    {
        (0x0000, 0x007F),
        (0x0080, 0x00FF),
        (0x0100, 0x017F),
        (0x0180, 0x024F)
    };

    foreach (var (start, end) in ranges)
    {
        for (int code = start; code <= end; code++)
        {
            GlyphId gid = font.Encoding.UnicodeToGid((uint)code);
            string line;
            if (gid == null || gid.Equals(notdefGlyph))
            {
                line = $"U+{code:X4}: Notdef";
            }
            else
            {
                line = $"U+{code:X4}: GlyphId={gid}";
            }
            lines.Add(line);
        }
    }

    // Write detection list to output file
    File.WriteAllLines(outputPath, lines);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - detection saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
