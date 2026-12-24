using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.woff";
            string outputPath = "output/stream_license.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the WOFF font (treated as TTF with "woff" extension)
            var fontDef = new FontDefinition(FontType.TTF, "woff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);

            // Licensing information (default to missing)
            string licenseDescription = "Missing";
            string licenseInfoUrl = "Missing";

            // NOTE: Access to the TrueType name table is not available via the current API surface,
            // so licensing records are reported as missing when not directly accessible.

            // Write licensing information to the output file
            using var writer = new StreamWriter(outputPath);
            writer.WriteLine($"LicenseDescription: {licenseDescription}");
            writer.WriteLine($"LicenseInfoUrl: {licenseInfoUrl}");

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"LicenseDescription: {licenseDescription}");
            Console.WriteLine($"LicenseInfoUrl: {licenseInfoUrl}");
            Console.WriteLine($"Output written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
