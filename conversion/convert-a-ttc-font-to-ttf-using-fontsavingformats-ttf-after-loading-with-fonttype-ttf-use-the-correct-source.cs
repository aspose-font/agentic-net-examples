using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Input font (treated as a collection with a single face)
    string inputPath = "samples/Montserrat-Regular.ttf";

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Create a FontDefinition for a TrueType collection (single face)
    var fontFileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));
    var fontDef = new FontDefinition(FontType.TTF, new[] { fontFileDef });

    // Open the font (first face will be selected)
    Font font = Font.Open(fontDef);

    // Prepare output path for the extracted TTF face
    string outputPath = "output/ExtractedFace1.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Save the first face to TTF format explicitly using SaveToFormat
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
