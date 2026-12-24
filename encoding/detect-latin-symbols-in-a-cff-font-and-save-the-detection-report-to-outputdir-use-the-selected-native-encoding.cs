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
    string outputPath = "output/LatinSymbolsReport.txt";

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
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Prepare report
    var sb = new StringBuilder();
    sb.AppendLine($"Font: {font.FontName}");
    sb.AppendLine($"Number of glyphs: {font.NumGlyphs}");
    sb.AppendLine("Latin symbols detection (Unicode -> GlyphId):");
    sb.AppendLine("-------------------------------------------------");

    int detectedCount = 0;

    // Basic Latin (U+0020‑U+007E) and Latin‑1 Supplement (U+00A0‑U+00FF)
    for (int code = 0x20; code <= 0x7E; code++)
    {
        AppendGlyphInfo(code);
    }
    for (int code = 0xA0; code <= 0xFF; code++)
    {
        AppendGlyphInfo(code);
    }

    void AppendGlyphInfo(int unicode)
    {
        GlyphId gid = font.Encoding.UnicodeToGid((uint)unicode);
        string glyphIdStr = gid?.ToString() ?? "null";
        // In most fonts, glyph id 0 is .notdef (missing)
        bool isMissing = glyphIdStr == "0" || gid == null;
        if (!isMissing) detectedCount++;
        sb.AppendLine($"U+{unicode:X4} ({char.ConvertFromUtf32(unicode)}) -> {(isMissing ? "missing" : glyphIdStr)}");
    }

    // Write report to file
    File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);

    // Summary
    Console.WriteLine($"Latin symbols detection saved to {outputPath}. Detected {detectedCount} symbols.");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
