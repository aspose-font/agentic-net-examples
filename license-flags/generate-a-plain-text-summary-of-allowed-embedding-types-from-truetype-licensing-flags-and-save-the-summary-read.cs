using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/embedding_summary.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Ensure we have a TtfFont to access OS/2 table
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve licensing flags
    var licenseFlags = ttfFont.TtfTables.Os2Table.GetLicenseFlags();

    // Build a plain‑text summary
    string summary = $"Font: {font.FontName}{Environment.NewLine}" +
                     $"Glyph count: {font.NumGlyphs}{Environment.NewLine}" +
                     $"Raw fsType value: {licenseFlags}{Environment.NewLine}" +
                     $"Embedding permissions:{Environment.NewLine}" +
                     $"{GenerateEmbeddingInfo(licenseFlags)}";

    // Save the summary
    File.WriteAllText(outputPath, summary);

    // Print short console summary
    Console.WriteLine($"Processed font '{font.FontName}' ({font.NumGlyphs} glyphs). Summary saved to {outputPath}.");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

// Helper to extract boolean flag names from LicenseFlags
static string GenerateEmbeddingInfo(object flags)
{
    var type = flags.GetType();
    var boolProps = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(p => p.PropertyType == typeof(bool));

    var lines = new List<string>();
    foreach (var prop in boolProps)
    {
        try
        {
            bool value = (bool)prop.GetValue(flags)!;
            if (value)
                lines.Add($"- {prop.Name}");
        }
        catch
        {
            // ignore any property access issues
        }
    }

    if (lines.Count == 0)
        return "  (no specific embedding flags detected)";

    return string.Join(Environment.NewLine, lines);
}
