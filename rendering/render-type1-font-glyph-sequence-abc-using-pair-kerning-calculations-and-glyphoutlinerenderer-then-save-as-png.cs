using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/ABC.png";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font (CFF Type1 compatible)
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Prepare text and compute kerning between pairs
    string text = "ABC";
    var gidA = font.Encoding.UnicodeToGid('A');
    var gidB = font.Encoding.UnicodeToGid('B');
    var gidC = font.Encoding.UnicodeToGid('C');

    double kernAB = font.Metrics.GetKerningValue(gidA, gidB);
    double kernBC = font.Metrics.GetKerningValue(gidB, gidC);

    // Render text to a PNG stream using RenderingUtils (works for the selected font)
    using Stream pngStream = RenderingUtils.DrawText(font, text, 72);

    // Save the PNG to the output file
    using (FileStream fileStream = File.Create(outputPath))
    {
        pngStream.CopyTo(fileStream);
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered \"{text}\" to {outputPath}");
    Console.WriteLine($"Kerning: A-B = {kernAB}, B-C = {kernBC}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
