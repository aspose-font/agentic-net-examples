using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Input WOFF2 font path (hardcoded)
    string inputPath = "samples/Montserrat-Regular.woff2";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Read the WOFF2 file into a byte array
    byte[] fontData = File.ReadAllBytes(inputPath);

    // Create a ByteContentStreamSource from the byte array
    var streamSource = new ByteContentStreamSource(fontData);

    // Define the font (source extension "woff2", type TTF for reading)
    var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff2", streamSource));

    // Open the font
    Font font = Font.Open(fontDefinition);

    // Output TTF path (hardcoded)
    string outputPath = "output/Montserrat-Regular.ttf";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Save the font as TTF using SaveToFormat
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary
    Console.WriteLine($"Converted '{font.FontName}' ({font.NumGlyphs} glyphs) to TTF at '{outputPath}'.");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
