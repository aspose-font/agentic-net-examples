using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/ParsedWithErrors.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font
    var fontDef = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    int errorCount = 0;
    using (var writer = new StreamWriter(outputPath))
    {
        foreach (GlyphId gid in glyphIds)
        {
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null) continue;

            // Use reflection to get the State property (avoids needing exact enum type)
            var stateProp = glyph.GetType().GetProperty("State");
            if (stateProp == null) continue;

            object? stateValue = stateProp.GetValue(glyph);
            if (stateValue != null && stateValue.ToString() == "ParsedWithErrors")
            {
                writer.WriteLine(gid.ToString());
                errorCount++;
            }
        }
    }

    // Summary output
    Console.WriteLine($"Font: {font.FontName}, Glyphs: {font.NumGlyphs}, Errors: {errorCount}, Report: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
