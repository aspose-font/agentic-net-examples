using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/glyph_mapping.csv";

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
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Multilingual text to map
    string text = "Hello, 世界! Привет! مرحبا";

    // Get glyph IDs for each character
    GlyphId[] glyphIds = font.GetGlyphsForText(text);

    // Write mapping to CSV
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine("Unicode,CodePoint,GlyphId");
        for (int i = 0; i < text.Length; i++)
        {
            char ch = text[i];
            uint codePoint = ch;
            // Handle surrogate pairs
            if (char.IsHighSurrogate(ch) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                codePoint = (uint)char.ConvertToUtf32(ch, text[i + 1]);
                i++; // skip low surrogate
            }

            GlyphId gid = glyphIds[i];
            string gidStr = gid?.ToString() ?? "null";
            writer.WriteLine($"{ch},{codePoint},{gidStr}");
        }
    }

    // Summary output
    Console.WriteLine($"Font \"{font.FontName}\" processed. Text length: {glyphIds.Length} glyphs. CSV saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
