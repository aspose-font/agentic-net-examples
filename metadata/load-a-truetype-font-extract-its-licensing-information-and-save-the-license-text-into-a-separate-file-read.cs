using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.TtfTables;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/license.txt";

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
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Attempt to retrieve the TTF name table via reflection
    object? nameTableObj = font.GetType().GetProperty("NameTable")?.GetValue(font);
    TtfNameTable? nameTable = nameTableObj as TtfNameTable;

    string? licenseText = null;
    if (nameTable != null)
    {
        // Use the LicenseDescription NameId if present
        var licenseId = TtfNameTable.NameId.LicenseDescription;
        try
        {
            licenseText = nameTable.GetNameById(licenseId);
        }
        catch
        {
            // Ignored – absence is a valid result
        }
    }

    // Fallback when no license description is found
    if (string.IsNullOrEmpty(licenseText))
    {
        licenseText = "No license description found.";
    }

    // Write the license text to the output file
    File.WriteAllText(outputPath, licenseText);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - License saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
