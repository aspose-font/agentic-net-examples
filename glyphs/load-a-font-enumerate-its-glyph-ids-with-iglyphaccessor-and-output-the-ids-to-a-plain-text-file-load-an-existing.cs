using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    string inputPath = "samples/SourceCodePro-Regular.otf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/glyph_ids.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    GlyphId[] glyphIds = font.GetAllGlyphIds();

    using (var writer = new StreamWriter(outputPath))
    {
        foreach (var gid in glyphIds)
        {
            writer.WriteLine(gid.ToString());
        }
    }

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
