using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/glyphs.bin";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Open the TrueType font
    Font font = Font.Open(FontType.TTF, inputPath);

    // Text to decode
    string text = "The quick brown fox";

    // Get glyph identifiers for the text
    GlyphId[] glyphIds = font.GetGlyphsForText(text);

    // Write glyph IDs to binary file (uint32 little‑endian)
    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
    {
        foreach (GlyphId gid in glyphIds)
        {
            if (gid is GlyphUInt32Id uintId)
            {
                uint value = uintId.Value;
                byte[] bytes = BitConverter.GetBytes(value);
                fs.Write(bytes, 0, bytes.Length);
            }
            else
            {
                // For non‑uint32 IDs, write zero (notdef)
                byte[] bytes = BitConverter.GetBytes(0u);
                fs.Write(bytes, 0, bytes.Length);
            }
        }
    }

    // Summary output
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Decoded \"{text}\" into {glyphIds.Length} glyph IDs.");
    Console.WriteLine($"Binary glyph IDs saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
