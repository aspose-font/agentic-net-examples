using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/os2_fstype.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access TTF‑specific tables
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Access the OS/2 table
    var os2Table = ttfFont.TtfTables?.Os2Table;
    string resultText;

    if (os2Table == null)
    {
        resultText = "OS/2 table not present.";
    }
    else
    {
        // Retrieve license flags (fsType)
        var licenseFlags = os2Table.GetLicenseFlags();
        // The LicenseFlags type provides a string representation of the flags.
        // If needed, its raw value can be obtained via ToString().
        resultText = $"OS/2 table present. License flags: {licenseFlags}";
    }

    // Write the result to the output file
    File.WriteAllText(outputPath, resultText);

    // Print a short summary
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) - {resultText} Output written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
