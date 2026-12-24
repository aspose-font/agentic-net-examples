using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/parsed_errors.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the font
    Font font = Font.Open(FontType.CFF, inputPath);

    // Get all glyph IDs
    GlyphId[] allGlyphIds = font.GetAllGlyphIds();

    // Prepare output directory
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    int errorCount = 0;
    using (var writer = new StreamWriter(outputPath))
    {
        // Write CSV header
        writer.WriteLine("GlyphId");

        // Iterate glyphs and record those with parsing errors
        foreach (GlyphId gid in allGlyphIds)
        {
            Glyph glyph = font.GetGlyphById(gid);
            // Assume Glyph.State returns a GlyphState enum with ParsedWithErrors member
            if (glyph.State == GlyphState.ParsedWithErrors)
            {
                writer.WriteLine(gid.ToString());
                errorCount++;
            }
        }
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - {errorCount} glyph(s) with parsing errors written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
