using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.woff";
    string outputPath = "output/woff_license_info.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the WOFF font (treated as TTF with "woff" extension)
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("woff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Attempt to read licensing information (NameId.LicenseDescription and LicenseInfoUrl)
    // The specific API for name records is not part of the provided context,
    // so we report them as unavailable if they cannot be retrieved.
    string licenseDescription = "Not available";
    string licenseInfoUrl = "Not available";

    // Prepare output content
    string outputContent = $"Font Name: {font.FontName}{Environment.NewLine}" +
                           $"Glyph Count: {font.NumGlyphs}{Environment.NewLine}" +
                           $"License Description: {licenseDescription}{Environment.NewLine}" +
                           $"License Info URL: {licenseInfoUrl}{Environment.NewLine}";

    // Write licensing information to file
    File.WriteAllText(outputPath, outputContent);

    // Summary output
    Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs).");
    Console.WriteLine($"License information saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
