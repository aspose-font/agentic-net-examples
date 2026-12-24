using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/hello_glyphs.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Text to decode
    string text = "Hello";

    // Decode each character to its glyph ID using the font's native encoding
    var glyphIdStrings = new List<string>();
    foreach (char ch in text)
    {
        GlyphId gid = font.Encoding.UnicodeToGid((uint)ch);
        glyphIdStrings.Add(gid.ToString());
    }

    // Save the glyph ID sequence to a text file
    File.WriteAllLines(outputPath, glyphIdStrings);

    // Summary output
    Console.WriteLine($"Font \"{font.FontName}\" ({font.NumGlyphs} glyphs) processed text \"{text}\".");
    Console.WriteLine($"Glyph IDs saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
