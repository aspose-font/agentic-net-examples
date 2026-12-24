using System;
using System.IO;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/license_report.txt";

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

    // Cast to TtfFont to access OS/2 table
    if (font is not TtfFont ttfFont)
    {
        Console.Error.WriteLine("The specified font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve OS/2 table and licensing flags
    var os2Table = ttfFont.TtfTables.Os2Table;
    var licenseFlags = os2Table.GetLicenseFlags();

    // Build report
    var reportWriter = new StringWriter();

    reportWriter.WriteLine($"Font Name: {font.FontName}");
    reportWriter.WriteLine($"Number of Glyphs: {font.NumGlyphs}");
    reportWriter.WriteLine();

    // Attempt to get raw fsType value via reflection (if available)
    var flagsType = licenseFlags.GetType();
    var rawValueField = flagsType.GetField("RawValue", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
    if (rawValueField != null)
    {
        var rawValue = rawValueField.GetValue(licenseFlags);
        reportWriter.WriteLine($"Raw fsType value: {rawValue}");
    }
    else
    {
        reportWriter.WriteLine("Raw fsType value: (unavailable)");
    }

    reportWriter.WriteLine("Interpreted Embedding Permissions:");
    // Enumerate public boolean properties that likely represent flags
    foreach (var prop in flagsType.GetProperties(BindingFlags.Instance | BindingFlags.Public))
    {
        if (prop.PropertyType == typeof(bool))
        {
            bool value = (bool)prop.GetValue(licenseFlags)!;
            reportWriter.WriteLine($"- {prop.Name}: {(value ? "Enabled" : "Disabled")}");
        }
    }

    // Write report to file
    File.WriteAllText(outputPath, reportWriter.ToString());

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
