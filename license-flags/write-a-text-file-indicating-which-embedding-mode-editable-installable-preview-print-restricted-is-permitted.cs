using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/license.txt";

    // Input file existence check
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
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve license flags
    var licenseFlags = ttfFont.TtfTables.Os2Table.GetLicenseFlags();

    // Build report
    var report = new System.Text.StringBuilder();
    report.AppendLine($"Font: {font.FontName}");
    report.AppendLine($"Glyph Count: {font.NumGlyphs}");
    report.AppendLine();

    if (licenseFlags.FSTypeAbsent)
    {
        report.AppendLine("fsType field is absent in the OS/2 table.");
    }
    else
    {
        report.AppendLine($"fsType raw value: 0x{licenseFlags.FSType:X4}");
        report.AppendLine($"Editable Embedding: {(licenseFlags.IsEditableEmbedding ? "Yes" : "No")}");
        report.AppendLine($"Installable Embedding: {(licenseFlags.IsInstallableEmbedding ? "Yes" : "No")}");
        report.AppendLine($"Preview and Print Embedding: {(licenseFlags.IsPreviewAndPrintEmbedding ? "Yes" : "No")}");
        report.AppendLine($"Restricted License Embedding: {(licenseFlags.IsRestrictedLicenseEmbedding ? "Yes" : "No")}");
    }

    // Write report to file
    File.WriteAllText(outputPath, report.ToString());

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - License report written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
