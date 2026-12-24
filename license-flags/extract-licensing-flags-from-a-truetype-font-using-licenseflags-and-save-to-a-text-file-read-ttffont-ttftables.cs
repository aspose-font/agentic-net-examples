using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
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

    // Open the TrueType font
    Font font = Font.Open(FontType.TTF, inputPath);
    if (font == null)
    {
        Console.Error.WriteLine("Failed to open font.");
        Environment.ExitCode = 1;
        return;
    }

    // Cast to TtfFont to access TTF-specific tables
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve licensing flags from OS/2 table
    LicenseFlags flags = ttfFont.TtfTables.Os2Table.GetLicenseFlags();

    // Prepare output content
    string content = $"Font Name: {font.FontName}{Environment.NewLine}" +
                     $"Number of Glyphs: {font.NumGlyphs}{Environment.NewLine}" +
                     $"FSTypeAbsent: {flags.FSTypeAbsent}{Environment.NewLine}" +
                     $"FSType (raw value): {flags.FSType}{Environment.NewLine}" +
                     $"IsBitmapOnlyEmbedding: {flags.IsBitmapOnlyEmbedding}{Environment.NewLine}" +
                     $"IsEditableEmbedding: {flags.IsEditableEmbedding}{Environment.NewLine}" +
                     $"IsInstallableEmbedding: {flags.IsInstallableEmbedding}{Environment.NewLine}" +
                     $"IsNoSubsettingEmbedding: {flags.IsNoSubsettingEmbedding}{Environment.NewLine}" +
                     $"IsPreviewAndPrintEmbedding: {flags.IsPreviewAndPrintEmbedding}{Environment.NewLine}" +
                     $"IsReservedType: {flags.IsReservedType}{Environment.NewLine}" +
                     $"IsRestrictedLicenseEmbedding: {flags.IsRestrictedLicenseEmbedding}{Environment.NewLine}";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Write the licensing information to the output file
    File.WriteAllText(outputPath, content);

    // Summary output
    Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs). License flags written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
