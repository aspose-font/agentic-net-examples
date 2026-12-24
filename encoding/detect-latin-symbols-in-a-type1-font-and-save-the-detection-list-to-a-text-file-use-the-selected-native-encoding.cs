using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Input and output paths (hard‑coded)
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/latin_symbols.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font (CFF used for Type1‑compatible detection)
    var fontDef = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Detect Latin symbols (ASCII printable range)
    var encoding = font.Encoding;
    var sb = new StringBuilder();

    for (int code = 0x20; code <= 0x7E; code++)
    {
        GlyphId gid = encoding.DecodeToGid((uint)code);
        if (gid == null)
        {
            sb.AppendLine($"U+{code:X4}: NotDef");
        }
        else
        {
            sb.AppendLine($"U+{code:X4}: GlyphId={gid}");
        }
    }

    // Write detection list to file
    File.WriteAllText(outputPath, sb.ToString());

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - detection saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
