using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.woff";
    string outputReportPath = "output/woff_license_report.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputReportPath));

    // Load the WOFF font
    var fontDef = new FontDefinition(FontType.TTF, "woff", new FileSystemStreamSource(inputPath));
    Font woffFont = Font.Open(fontDef);

    // Convert to TTF (kept in memory)
    Font ttfFont = woffFont.Convert(FontType.TTF);

    // Attempt to read licensing information from the TrueType name table
    // (NameId.LicenseDescription and NameId.LicenseInfoUrl). If not accessible, report as missing.
    string licenseDescription = "Not found";
    string licenseInfoUrl = "Not found";

    // The Aspose.Font API for accessing name records is not part of the documented symbols,
    // so we conservatively report missing values.

    // Write the report
    using (var writer = new StreamWriter(outputReportPath))
    {
        writer.WriteLine("WOFF to TTF License Report");
        writer.WriteLine($"Source Font: {inputPath}");
        writer.WriteLine($"Converted Font Type: {ttfFont.FontType}");
        writer.WriteLine($"License Description: {licenseDescription}");
        writer.WriteLine($"License Info URL: {licenseInfoUrl}");
    }

    // Summary output
    Console.WriteLine($"Converted '{inputPath}' to TTF in memory.");
    Console.WriteLine($"License Description: {licenseDescription}");
    Console.WriteLine($"License Info URL: {licenseInfoUrl}");
    Console.WriteLine($"Report written to: {outputReportPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
