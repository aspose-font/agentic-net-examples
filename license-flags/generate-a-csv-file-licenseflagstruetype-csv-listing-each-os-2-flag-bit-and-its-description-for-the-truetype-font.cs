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
    string outputPath = "output/LicenseFlagsTrueType.csv";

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
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access OS/2 table
    if (font is not TtfFont ttfFont)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve license flags from OS/2 table
    var licenseFlags = ttfFont.TtfTables.Os2Table.GetLicenseFlags();

    // Prepare CSV output
    using var writer = new StreamWriter(outputPath);
    writer.WriteLine("Flag,IsSet,Description");

    // Use reflection to enumerate boolean flag properties
    PropertyInfo[] properties = licenseFlags.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
    foreach (var prop in properties)
    {
        if (prop.PropertyType == typeof(bool))
        {
            bool isSet = (bool)prop.GetValue(licenseFlags)!;
            string flagName = prop.Name;
            writer.WriteLine($"{flagName},{isSet},{flagName}");
        }
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - License flags written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
