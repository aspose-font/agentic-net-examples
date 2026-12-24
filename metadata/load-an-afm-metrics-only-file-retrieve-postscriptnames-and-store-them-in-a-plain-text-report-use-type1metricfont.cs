using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Input font (CFF metrics‑only file)
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Create FontDefinition for a CFF font
    var fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));
    var fontDef = new FontDefinition(FontType.CFF, fileDef);

    // Open the font (will be a Type1MetricFont)
    Font font = Font.Open(fontDef);

    // Retrieve PostscriptNames
    var psNames = font.PostscriptNames;
    string report = $"Postscript Names for \"{inputPath}\":\n";
    report += psNames != null ? psNames.ToString() : "(none)";

    // Output report
    string outputPath = "output/afm_report.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    File.WriteAllText(outputPath, report);

    // Summary
    Console.WriteLine($"Font \"{font.FontName}\" ({font.NumGlyphs} glyphs) processed.");
    Console.WriteLine($"Report written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
