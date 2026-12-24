using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/head.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font as TrueType and cast to TtfFont
    Font genericFont = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = genericFont as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Gather head table related data (using available public properties)
    var metrics = ttfFont.Metrics as TtfFontMetrics;
    if (metrics == null)
    {
        Console.Error.WriteLine("Unable to retrieve TtfFontMetrics.");
        Environment.ExitCode = 1;
        return;
    }

    // Build head table information string
    var headInfo = new System.Text.StringBuilder();
    headInfo.AppendLine($"Font Name: {ttfFont.FontName}");
    headInfo.AppendLine($"Number of Glyphs: {ttfFont.NumGlyphs}");
    headInfo.AppendLine($"Units per EM: {metrics.UnitsPerEM}");
    headInfo.AppendLine($"Ascender: {metrics.Ascender}");
    headInfo.AppendLine($"Descender: {metrics.Descender}");
    headInfo.AppendLine($"Typographic Ascender: {metrics.TypoAscender}");
    headInfo.AppendLine($"Typographic Descender: {metrics.TypoDescender}");
    headInfo.AppendLine($"Typographic Line Gap: {metrics.TypoLineGap}");
    headInfo.AppendLine($"Line Gap: {metrics.LineGap}");
    headInfo.AppendLine($"Font BBox: {metrics.FontBBox}");
    headInfo.AppendLine($"Font Matrix: {metrics.FontMatrix}");

    // Write head information to output file
    File.WriteAllText(outputPath, headInfo.ToString());

    // Summary output
    Console.WriteLine($"Processed font \"{ttfFont.FontName}\" ({ttfFont.NumGlyphs} glyphs). Head data saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
