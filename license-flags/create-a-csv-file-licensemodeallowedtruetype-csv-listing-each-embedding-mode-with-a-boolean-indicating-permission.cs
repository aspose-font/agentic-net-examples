using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/LicenseModeAllowedTrueType.csv";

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

    // Determine embedding permissions (using typical LicenseFlags properties)
    bool editableEmbedding = false;
    bool installableEmbedding = false;
    bool previewPrintEmbedding = false;
    bool fstypeAbsent = false;

    // Use reflection as a fallback if properties are not directly available
    var type = licenseFlags.GetType();

    var editableProp = type.GetProperty("EditableEmbedding");
    if (editableProp != null && editableProp.PropertyType == typeof(bool))
        editableEmbedding = (bool)editableProp.GetValue(licenseFlags);

    var installableProp = type.GetProperty("InstallableEmbedding");
    if (installableProp != null && installableProp.PropertyType == typeof(bool))
        installableEmbedding = (bool)installableProp.GetValue(licenseFlags);

    var previewPrintProp = type.GetProperty("PreviewAndPrintEmbedding");
    if (previewPrintProp != null && previewPrintProp.PropertyType == typeof(bool))
        previewPrintEmbedding = (bool)previewPrintProp.GetValue(licenseFlags);

    var absentProp = type.GetProperty("FSTypeAbsent");
    if (absentProp != null && absentProp.PropertyType == typeof(bool))
        fstypeAbsent = (bool)absentProp.GetValue(licenseFlags);

    // Prepare CSV content
    var csvLines = new[]
    {
        "EmbeddingMode,Allowed",
        $"EditableEmbedding,{editableEmbedding}",
        $"InstallableEmbedding,{installableEmbedding}",
        $"PreviewAndPrintEmbedding,{previewPrintEmbedding}",
        $"FSTypeAbsent,{fstypeAbsent}"
    };

    // Write CSV file
    File.WriteAllLines(outputPath, csvLines);

    // Summary output
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) - License flags CSV written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
