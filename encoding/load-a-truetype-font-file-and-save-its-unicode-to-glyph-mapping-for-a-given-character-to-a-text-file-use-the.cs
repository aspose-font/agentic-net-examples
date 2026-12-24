using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/mapping.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    string characters = "A"; // characters to map
    using (var writer = new StreamWriter(outputPath))
    {
        foreach (char ch in characters)
        {
            uint code = ch;
            GlyphId gid = font.Encoding.UnicodeToGid(code);
            writer.WriteLine($"U+{code:X4} -> {gid}");
        }
    }

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) mapping saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
