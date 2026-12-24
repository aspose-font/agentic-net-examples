using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/GlyphIdByUnicodeTrueType.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Open CSV for writing
    using (var writer = new StreamWriter(outputPath, false))
    {
        // Write header
        writer.WriteLine("Unicode,GlyphId");

        // Iterate over Unicode BMP (U+0000 to U+FFFF)
        for (uint code = 0; code <= 0xFFFF; code++)
        {
            GlyphId gid = font.Encoding.UnicodeToGid(code);
            string gidStr = gid?.ToString() ?? "notdef";

            // If the mapping returns the .notdef glyph (usually id 0), keep it explicit
            writer.WriteLine($"U+{code:X4},{gidStr}");
        }
    }

    // Summary output
    Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs). CSV saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
