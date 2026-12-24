using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/latin_detection_report.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the CFF font
    var fontDef = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Prepare detection report
    var sb = new StringBuilder();
    sb.AppendLine($"Font: {font.FontName}");
    sb.AppendLine($"Glyph Count: {font.NumGlyphs}");
    sb.AppendLine("Latin Symbol Detection (Unicode -> GlyphId)");
    sb.AppendLine("-------------------------------------------------");

    // Get the .notdef glyph id (Unicode 0)
    GlyphId notdefId = font.Encoding.UnicodeToGid(0);

    // Helper to format GlyphId
    string GlyphIdToString(GlyphId gid) => gid?.ToString() ?? "null";

    // Detect basic Latin (U+0020 to U+007E) and Latin-1 Supplement (U+00A0 to U+00FF)
    for (uint code = 0x20; code <= 0x7E; code++)
    {
        GlyphId gid = font.Encoding.UnicodeToGid(code);
        bool present = gid != null && gid != notdefId;
        sb.AppendLine($"U+{code:X4} '{(char)code}' : {(present ? GlyphIdToString(gid) : "missing")}");
    }
    for (uint code = 0xA0; code <= 0xFF; code++)
    {
        GlyphId gid = font.Encoding.UnicodeToGid(code);
        bool present = gid != null && gid != notdefId;
        sb.AppendLine($"U+{code:X4} '{(char)code}' : {(present ? GlyphIdToString(gid) : "missing")}");
    }

    // Write report to file
    File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Latin detection report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
