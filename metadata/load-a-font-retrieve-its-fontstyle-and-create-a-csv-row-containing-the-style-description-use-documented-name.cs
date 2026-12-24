using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/font_report.csv";

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    string fontName = font.FontName ?? "N/A";
    string fontStyle = font.FontStyle.ToString();

    string csvLine = $"\"{fontName}\",\"{fontStyle}\"";

    File.WriteAllText(outputPath, csvLine);

    Console.WriteLine($"Processed font '{fontName}' with style '{fontStyle}'. Output written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
