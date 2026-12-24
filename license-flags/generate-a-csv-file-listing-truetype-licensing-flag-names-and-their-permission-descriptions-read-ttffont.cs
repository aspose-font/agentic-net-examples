using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/license_flags.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access OS/2 table
    if (font is not TtfFont ttfFont)
    {
        Console.Error.WriteLine("The selected font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    var os2Table = ttfFont.TtfTables?.Os2Table;
    if (os2Table == null)
    {
        Console.Error.WriteLine("OS/2 table not found in the font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve licensing flags
    var licenseFlags = os2Table.GetLicenseFlags();
    if (licenseFlags == null)
    {
        Console.Error.WriteLine("Failed to retrieve licensing flags.");
        Environment.ExitCode = 1;
        return;
    }

    // Prepare description dictionary for known flags
    var descriptions = new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "InstallableEmbedding", "Font may be embedded and permanently installed." },
        { "RestrictedLicenseEmbedding", "Font may be embedded but only temporarily." },
        { "PreviewAndPrintEmbedding", "Font may be embedded for preview and print only." },
        { "EditableEmbedding", "Font may be embedded and edited." },
        { "NoSubsetting", "Font may not be subsetted." },
        { "BitmapEmbeddingOnly", "Only bitmap glyphs may be embedded." }
    };

    // Use reflection to discover boolean flag properties
    var flagType = licenseFlags.GetType();
    var boolProps = flagType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                            .Where(p => p.PropertyType == typeof(bool));

    var csvLines = new System.Collections.Generic.List<string>();
    csvLines.Add("FlagName,Description");

    // Determine raw fsType value if available
    long rawValue = -1;
    var rawProp = flagType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                          .FirstOrDefault(p => (p.PropertyType == typeof(int) || p.PropertyType == typeof(uint) || p.PropertyType == typeof(long) || p.PropertyType == typeof(ulong)) && (p.Name.Equals("RawValue", StringComparison.OrdinalIgnoreCase) || p.Name.Equals("Value", StringComparison.OrdinalIgnoreCase)));
    if (rawProp != null)
    {
        object rawObj = rawProp.GetValue(licenseFlags);
        if (rawObj != null)
            rawValue = Convert.ToInt64(rawObj);
    }

    // If raw value is zero, treat as FSTypeAbsent
    if (rawValue == 0)
    {
        csvLines.Add($"FSTypeAbsent,No licensing restrictions (fsType = 0)");
    }

    // Add each true flag
    foreach (var prop in boolProps)
    {
        bool isSet = (bool)prop.GetValue(licenseFlags);
        if (isSet)
        {
            string name = prop.Name;
            string desc = descriptions.TryGetValue(name, out var d) ? d : "Unknown";
            csvLines.Add($"{name},{desc}");
        }
    }

    // Write CSV to output file
    File.WriteAllLines(outputPath, csvLines);

    // Summary output
    Console.WriteLine($"{Path.GetFileName(inputPath)} processed. Flags written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
