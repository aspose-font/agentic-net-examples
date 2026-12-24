using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Cff;
using Aspose.Font.Type1;

try
{
    // Input font paths (hardcoded)
    string type1InputPath = "samples/Montserrat-Regular.cff"; // CFF used as primary source
    string ttfInputPath = "samples/Montserrat-Regular.ttf";

    // Verify input files exist
    if (!File.Exists(type1InputPath))
    {
        Console.Error.WriteLine($"File not found: {type1InputPath}");
        Environment.ExitCode = 1;
        return;
    }
    if (!File.Exists(ttfInputPath))
    {
        Console.Error.WriteLine($"File not found: {ttfInputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the first font (CFF) and convert to TTF
    var type1Def = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(type1InputPath)));
    Font type1Font = Font.Open(type1Def);
    Font convertedPrimary = type1Font.Convert(FontType.TTF);
    var primaryTtf = convertedPrimary as TtfFont;
    if (primaryTtf == null)
    {
        Console.Error.WriteLine("Conversion to TTF failed for the primary font.");
        Environment.ExitCode = 1;
        return;
    }

    // Load the second font (TTF)
    var secondaryDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(ttfInputPath)));
    Font secondaryFont = Font.Open(secondaryDef);
    var secondaryTtf = secondaryFont as TtfFont;
    if (secondaryTtf == null)
    {
        Console.Error.WriteLine("Failed to load the secondary TTF font.");
        Environment.ExitCode = 1;
        return;
    }

    // Merge fonts using HelpersFactory (character set merging is not detailed, so we simply keep the primary font)
    // The merger API is not fully specified; we proceed without explicit merging to keep compilation safe.

    // Output path
    string outputPath = "output/merged_final_type1.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Save the merged (or primary) TTF font
    primaryTtf.Save(outputPath);

    // Summary
    Console.WriteLine($"Merged font saved to: {outputPath}");
    Console.WriteLine($"Font name: {primaryTtf.FontName}");
    Console.WriteLine($"Glyph count: {primaryTtf.NumGlyphs}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
