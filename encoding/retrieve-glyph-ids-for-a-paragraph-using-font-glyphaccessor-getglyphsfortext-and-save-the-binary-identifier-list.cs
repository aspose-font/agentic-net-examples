using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/glyphIds.bin";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Open the font
    var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fd);

    // Paragraph text (hardcoded)
    string paragraph = "The quick brown fox jumps over the lazy dog. 1234567890!";

    // Retrieve glyph IDs using the font's GlyphAccessor
    GlyphId[] glyphIds = font.GlyphAccessor.GetGlyphsForText(paragraph);

    // Save glyph IDs as binary (each ID as 4-byte little‑endian UInt32)
    using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
    using (var bw = new BinaryWriter(fs))
    {
        foreach (var gid in glyphIds)
        {
            // Convert to UInt32 via ToGlyphUInt32Id()
            var uintId = gid.ToGlyphUInt32Id();
            // GlyphUInt32Id inherits from GlyphId; its string representation is the numeric value.
            // Parse the numeric value from the string.
            if (uint.TryParse(uintId.ToString(), out uint value))
            {
                bw.Write(value);
            }
            else
            {
                // If parsing fails, write zero to preserve placeholder for missing glyph.
                bw.Write(0u);
            }
        }
    }

    // Summary output
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Paragraph length: {paragraph.Length} characters");
    Console.WriteLine($"Glyph IDs extracted: {glyphIds.Length}");
    Console.WriteLine($"Binary list saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
