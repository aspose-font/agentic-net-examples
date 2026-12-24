using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/glyph_report.csv";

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

    // Retrieve all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    // Build CSV content
    var sb = new StringBuilder();
    sb.AppendLine("GlyphId,WidthVectorY,LeftSidebearingY");

    foreach (GlyphId gid in glyphIds)
    {
        Glyph glyph = font.GetGlyphById(gid);
        // If the glyph is empty, still output its ID with empty metric values
        string widthY = glyph.IsEmpty ? "" : glyph.WidthVectorY.ToString();
        string lsbY = glyph.IsEmpty ? "" : glyph.LeftSidebearingY.ToString();

        sb.AppendLine($"{gid},{widthY},{lsbY}");
    }

    // Write CSV to file
    File.WriteAllText(outputPath, sb.ToString());

    // Summary output
    Console.WriteLine($"Font \"{font.FontName}\" contains {glyphIds.Length} glyphs. CSV report written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
