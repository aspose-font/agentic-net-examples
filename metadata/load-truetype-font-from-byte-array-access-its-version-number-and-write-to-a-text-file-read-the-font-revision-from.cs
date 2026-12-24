using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fontinfo.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load font data into a byte array
    byte[] fontData = File.ReadAllBytes(inputPath);

    // Open the font from the byte array as TrueType
    Font font = Font.Open(FontType.TTF, fontData);
    if (font == null)
    {
        Console.Error.WriteLine("Failed to open font.");
        Environment.ExitCode = 1;
        return;
    }

    // Cast to TtfFont to access TTF‑specific tables
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Access the Head table to read version information
    TtfHeadTable headTable = ttfFont.TtfTables.HeadTable;
    float headVersion = headTable.Version;
    float fontRevision = headTable.FontRevision;

    // Prepare output content
    string content = $"Font Name: {font.FontName}{Environment.NewLine}" +
                     $"Glyph Count: {font.NumGlyphs}{Environment.NewLine}" +
                     $"Head Table Version: {headVersion}{Environment.NewLine}" +
                     $"Font Revision: {fontRevision}{Environment.NewLine}";

    // Write the information to the output file
    File.WriteAllText(outputPath, content);

    // Summary output
    Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs).");
    Console.WriteLine($"Head Version: {headVersion}, Revision: {fontRevision}");
    Console.WriteLine($"Info written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
