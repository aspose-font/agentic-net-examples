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
    string outputPath = "output/license_info.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access OS/2 table
    if (font is not TtfFont ttfFont)
    {
        Console.Error.WriteLine("The selected font is not a TrueType/OpenType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve licensing flags
    var os2Table = ttfFont.TtfTables?.Os2Table;
    var licenseFlags = os2Table?.GetLicenseFlags();

    // Build licensing description
    var sb = new System.Text.StringBuilder();
    sb.AppendLine($"Font: {font.FontName}");
    sb.AppendLine($"Glyph Count: {font.NumGlyphs}");
    sb.AppendLine();

    if (licenseFlags == null)
    {
        sb.AppendLine("Licensing Flags: Not present (FSTypeAbsent).");
    }
    else
    {
        sb.AppendLine("Licensing Flags:");
        // Output all public boolean properties
        foreach (PropertyInfo prop in licenseFlags.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (prop.PropertyType == typeof(bool))
            {
                bool value = (bool)prop.GetValue(licenseFlags)!;
                sb.AppendLine($"- {prop.Name}: {value}");
            }
            else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(uint))
            {
                // Assume this may be the raw fsType value
                var raw = prop.GetValue(licenseFlags);
                sb.AppendLine($"- {prop.Name}: {raw}");
            }
        }
    }

    // Write the result to the output file
    File.WriteAllText(outputPath, sb.ToString());

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) – licensing info written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
