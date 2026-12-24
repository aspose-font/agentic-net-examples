using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/TrueTypeEmbeddingReport.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    var os2Table = ttfFont.TtfTables?.Os2Table;
    var licenseFlags = os2Table?.GetLicenseFlags();

    var report = $"Font Name: {font.FontName}{Environment.NewLine}" +
                 $"Number of Glyphs: {font.NumGlyphs}{Environment.NewLine}";

    if (licenseFlags != null)
    {
        report += $"License Flags: {licenseFlags}{Environment.NewLine}";
    }
    else
    {
        report += "License Flags: (fsType absent)" + Environment.NewLine;
    }

    File.WriteAllText(outputPath, report);
    Console.WriteLine($"Report generated: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
