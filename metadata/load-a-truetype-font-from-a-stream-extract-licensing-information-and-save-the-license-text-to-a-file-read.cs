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

    // Load the font from a stream
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Attempt to extract license description from the name table
    string licenseText = null;
    var nameTableProp = font.GetType().GetProperty("NameTable");
    if (nameTableProp != null)
    {
        var nameTable = nameTableProp.GetValue(font) as TtfNameTable;
        if (nameTable != null)
        {
            // Use the LicenseDescription NameId if present
            string desc = nameTable.GetNameById(TtfNameTable.NameId.LicenseDescription);
            if (!string.IsNullOrEmpty(desc))
            {
                licenseText = desc;
            }
        }
    }

    if (licenseText == null)
    {
        licenseText = "License description not found.";
    }

    // Save the license text to the output file
    File.WriteAllText(outputPath, licenseText);

    // Summary output
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"License information saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
