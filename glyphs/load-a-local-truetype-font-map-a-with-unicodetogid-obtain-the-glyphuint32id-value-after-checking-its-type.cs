using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputTtfPath = "samples/Montserrat-Regular.ttf";
    string inputOtfPath = "samples/SourceCodePro-Regular.otf";
    string reportPath = "output/glyph_report.txt";
    string summaryPath = "output/font_summary.txt";

    // Verify input files exist
    if (!File.Exists(inputTtfPath))
    {
        Console.Error.WriteLine($"File not found: {inputTtfPath}");
        Environment.ExitCode = 1;
        return;
    }
    if (!File.Exists(inputOtfPath))
    {
        Console.Error.WriteLine($"File not found: {inputOtfPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directories exist
    Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
    Directory.CreateDirectory(Path.GetDirectoryName(summaryPath)!);

    // Load the TrueType font
    var ttfDef = new FontDefinition(FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputTtfPath)));
    Font ttfFont = Font.Open(ttfDef);

    // Map character 'A' to glyph ID
    GlyphId glyphId = ttfFont.Encoding.UnicodeToGid((uint)'A');

    // Extract the uint value if the ID is a GlyphUInt32Id
    uint glyphValue = 0;
    if (glyphId is GlyphUInt32Id uintId)
    {
        glyphValue = uintId.Value;
    }
    else
    {
        Console.Error.WriteLine("Unexpected glyph ID type for character 'A'.");
        Environment.ExitCode = 1;
        return;
    }

    // Construct a new GlyphUInt32Id from the extracted value
    GlyphUInt32Id reconstructedId = new GlyphUInt32Id(glyphValue);

    // Write the glyph identifier report
    string reportContent = $"Character: 'A'{Environment.NewLine}" +
                           $"Original Glyph ID Type: {glyphId.GetType().Name}{Environment.NewLine}" +
                           $"Glyph UInt32 Value: {glyphValue}{Environment.NewLine}" +
                           $"Reconstructed ID Type: {reconstructedId.GetType().Name}{Environment.NewLine}" +
                           $"Reconstructed Value: {reconstructedId.Value}";
    File.WriteAllText(reportPath, reportContent);

    // Load a second font (OpenType) and handle possible missing glyphs
    var otfDef = new FontDefinition(FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputOtfPath)));
    Font otfFont = Font.Open(otfDef);

    // Attempt to get glyph for character 'Z' (may be missing)
    GlyphId glyphZ = otfFont.Encoding.UnicodeToGid((uint)'Z');
    bool glyphZExists = glyphZ != null && !(glyphZ is GlyphStringId) && !(glyphZ is GlyphUInt32Id && ((GlyphUInt32Id)glyphZ).Value == 0);

    // Prepare summary
    string summaryContent = $"TTF Font: {ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs){Environment.NewLine}" +
                            $"OTF Font: {otfFont.FontName} ({otfFont.NumGlyphs} glyphs){Environment.NewLine}" +
                            $"Glyph for 'Z' in OTF font exists: {glyphZExists}{Environment.NewLine}" +
                            $"Report written to: {reportPath}";
    File.WriteAllText(summaryPath, summaryContent);

    // Print short summary to console
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) processed.");
    Console.WriteLine($"Report saved to: {reportPath}");
    Console.WriteLine($"Summary saved to: {summaryPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
