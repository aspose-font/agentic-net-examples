using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/EmbeddingModesTrueType.txt";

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
    var fd = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font genericFont = Font.Open(fd);
    TtfFont ttfFont = genericFont as TtfFont;

    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast the loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Access OS/2 table and licensing flags
    var os2Table = ttfFont.TtfTables?.Os2Table;
    string description;

    if (os2Table == null)
    {
        description = "OS/2 table not present; cannot determine embedding flags.";
    }
    else
    {
        var licenseFlags = os2Table.GetLicenseFlags();

        if (licenseFlags == null)
        {
            description = "License flags not present (fsType absent).";
        }
        else
        {
            // Build description based on flag properties (if they exist)
            var parts = new System.Collections.Generic.List<string>();

            // The LicenseFlags class typically provides boolean properties for each mode.
            // Use reflection to safely read known properties without assuming their existence.
            var type = licenseFlags.GetType();

            var installableProp = type.GetProperty("InstallableEmbedding");
            var editableProp = type.GetProperty("EditableEmbedding");
            var previewPrintProp = type.GetProperty("PreviewAndPrintEmbedding");
            var restrictedProp = type.GetProperty("RestrictedEmbedding");

            if (installableProp?.GetValue(licenseFlags) is bool installable && installable)
                parts.Add("Installable Embedding allowed");
            if (editableProp?.GetValue(licenseFlags) is bool editable && editable)
                parts.Add("Editable Embedding allowed");
            if (previewPrintProp?.GetValue(licenseFlags) is bool previewPrint && previewPrint)
                parts.Add("Preview and Print Embedding allowed");
            if (restrictedProp?.GetValue(licenseFlags) is bool restricted && restricted)
                parts.Add("Restricted Embedding (no embedding allowed)");

            if (parts.Count == 0)
                description = "No embedding permissions granted (fsType = 0).";
            else
                description = "Embedding permissions:\n- " + string.Join("\n- ", parts);
        }
    }

    // Write description to output file
    File.WriteAllText(outputPath, description);

    // Print short summary
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) -> {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
