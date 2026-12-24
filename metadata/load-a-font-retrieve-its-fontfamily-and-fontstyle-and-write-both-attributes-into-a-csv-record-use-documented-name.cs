using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/fontinfo.csv";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve attributes
    string family = font.FontFamily ?? "N/A";
    string style = font.FontStyle.ToString();

    // Write CSV
    using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
    {
        writer.WriteLine("FontFamily,FontStyle");
        writer.WriteLine($"{EscapeCsv(family)},{EscapeCsv(style)}");
    }

    // Summary
    Console.WriteLine($"FontFamily: {family}, FontStyle: {style}");
    Console.WriteLine($"CSV written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

// Helper to escape CSV fields
static string EscapeCsv(string field)
{
    if (field.Contains('"'))
        field = field.Replace("\"", "\"\"");
    if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
        field = $"\"{field}\"";
    return field;
}
