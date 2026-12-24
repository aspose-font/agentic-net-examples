using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Default paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/LicenseFlagsDescriptionTrueType.txt";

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
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access OS/2 table
    if (font is not TtfFont ttfFont)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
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

    var licenseFlags = os2Table.GetLicenseFlags();

    // Build description
    var sb = new StringBuilder();
    sb.AppendLine($"Font Name: {font.FontName}");
    sb.AppendLine($"Number of Glyphs: {font.NumGlyphs}");
    sb.AppendLine();
    sb.AppendLine("OS/2 Table Licensing Flags (fsType):");
    sb.AppendLine($"  Raw fsType value: 0x{licenseFlags.FSType:X4}");
    sb.AppendLine($"  FSTypeAbsent (no fsType field): {licenseFlags.FSTypeAbsent}");
    sb.AppendLine();
    sb.AppendLine("Interpretation of flags:");
    sb.AppendLine($"  IsEditableEmbedding: {(licenseFlags.IsEditableEmbedding ? "Allowed (editable embedding)" : "Not allowed")}");
    sb.AppendLine($"  IsInstallableEmbedding: {(licenseFlags.IsInstallableEmbedding ? "Allowed (installable embedding)" : "Not allowed")}");
    sb.AppendLine($"  IsPreviewAndPrintEmbedding: {(licenseFlags.IsPreviewAndPrintEmbedding ? "Allowed (preview & print embedding)" : "Not allowed")}");
    sb.AppendLine($"  IsRestrictedLicenseEmbedding: {(licenseFlags.IsRestrictedLicenseEmbedding ? "Restricted license embedding" : "No restriction")}");
    sb.AppendLine($"  IsNoSubsettingEmbedding: {(licenseFlags.IsNoSubsettingEmbedding ? "Embedding without subsetting only" : "Subsetting allowed")}");
    sb.AppendLine($"  IsBitmapOnlyEmbedding: {(licenseFlags.IsBitmapOnlyEmbedding ? "Bitmap-only embedding" : "Outline embedding allowed")}");
    sb.AppendLine($"  IsReservedType: {(licenseFlags.IsReservedType ? "Reserved type set" : "Not set")}");
    sb.AppendLine($"  IsReservedType (additional): {(licenseFlags.IsReservedType ? "Reserved bits are set" : "Reserved bits are clear")}");

    // Write to output file
    File.WriteAllText(outputPath, sb.ToString());

    // Summary
    Console.WriteLine($"License flags description written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
