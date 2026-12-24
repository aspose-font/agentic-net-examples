using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/latin-detection.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the Type1/CFF font
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Get the native encoding
    IFontEncoding encoding = font.Encoding;

    // Prepare detection summary
    using var writer = new StreamWriter(outputPath);
    int total = 0;
    int found = 0;

    // Latin uppercase A-Z
    for (uint code = 0x0041; code <= 0x005A; code++)
    {
        total++;
        GlyphId gid = encoding.DecodeToGid(code);
        if (gid != null)
        {
            found++;
            writer.WriteLine($"{code:X4} {char.ConvertFromUtf32((int)code)} => {gid}");
        }
        else
        {
            writer.WriteLine($"{code:X4} {char.ConvertFromUtf32((int)code)} => notdef");
        }
    }

    // Latin lowercase a-z
    for (uint code = 0x0061; code <= 0x007A; code++)
    {
        total++;
        GlyphId gid = encoding.DecodeToGid(code);
        if (gid != null)
        {
            found++;
            writer.WriteLine($"{code:X4} {char.ConvertFromUtf32((int)code)} => {gid}");
        }
        else
        {
            writer.WriteLine($"{code:X4} {char.ConvertFromUtf32((int)code)} => notdef");
        }
    }

    writer.Flush();

    // Summary output
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Latin symbols processed: {total}, found: {found}");
    Console.WriteLine($"Detection summary saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
