using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs; // GlyphId and related types are defined here
using Aspose.Font.TtfHelpers; // HelpersFactory is defined in this namespace

try
{
    // Input font (using a TrueType font as the available sample)
    string inputPath = "samples/Montserrat-Regular.ttf";

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output SVG file
    string outputPath = "output/Montserrat-Regular.svg";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Create font definition for the TTF font
    var fontDefinition = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );

    // Open the font (first face)
    Font font = Font.Open(fontDefinition);

    // Save the font to SVG format
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.SVG);
    }

    // Summary
    Console.WriteLine($"Converted \"{font.FontName}\" ({font.NumGlyphs} glyphs) to SVG at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
