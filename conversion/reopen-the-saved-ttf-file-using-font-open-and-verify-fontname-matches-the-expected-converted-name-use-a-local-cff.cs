using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/Montserrat-Regular_converted.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Open the CFF font
    var fontDefinition = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font cffFont = Font.Open(fontDefinition);

    // Convert to TTF
    Font ttfFont = cffFont.Convert(FontType.TTF);

    // Save the converted TTF font
    using (FileStream outStream = File.Create(outputPath))
    {
        ttfFont.Save(outStream);
    }

    // Reopen the saved TTF font
    Font reopenedFont = Font.Open(FontType.TTF, outputPath);

    // Verify the font name matches the original
    string originalName = cffFont.FontName;
    string reopenedName = reopenedFont.FontName;

    if (!string.Equals(originalName, reopenedName, StringComparison.Ordinal))
    {
        Console.Error.WriteLine($"Font name mismatch after conversion. Expected: {originalName}, Got: {reopenedName}");
        Environment.ExitCode = 1;
        return;
    }

    // Print summary
    Console.WriteLine($"Converted '{inputPath}' to '{outputPath}'.");
    Console.WriteLine($"Font Name: {reopenedName}");
    Console.WriteLine($"Glyph Count: {reopenedFont.NumGlyphs}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
