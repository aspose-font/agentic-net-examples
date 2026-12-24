using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/EmbeddingPermissionsTrueType.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font
    Font font = Font.Open(FontType.TTF, new FileSystemStreamSource(inputPath));
    var ttfFont = font as Aspose.Font.Ttf.TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Access OS/2 table and license flags
    var os2Table = ttfFont.TtfTables.Os2Table;
    var licenseFlags = os2Table.GetLicenseFlags();

    // Build a dictionary of boolean properties (embedding permissions)
    var permissions = new Dictionary<string, bool>();
    foreach (PropertyInfo prop in licenseFlags.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
    {
        if (prop.PropertyType == typeof(bool) && prop.CanRead)
        {
            bool value = (bool)prop.GetValue(licenseFlags)!;
            permissions[prop.Name] = value;
        }
    }

    // Serialize to JSON
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(permissions, jsonOptions);
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - permissions saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
