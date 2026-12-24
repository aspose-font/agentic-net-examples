using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/font_version.txt";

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
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access TTF specific tables
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve version and font revision from the head table
    float version = ttfFont.TtfTables.HeadTable.Version;
    float revision = ttfFont.TtfTables.HeadTable.FontRevision;

    // Write version information to the output text file
    string content = $"Version: {version}\nFontRevision: {revision}";
    File.WriteAllText(outputPath, content);

    // Print a short summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - version info written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
