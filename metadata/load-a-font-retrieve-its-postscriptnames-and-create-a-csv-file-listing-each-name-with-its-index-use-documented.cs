using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/postscript_names.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve PostscriptNames
    MultiLanguageString postscriptNames = font.PostscriptNames;

    // Helper to escape CSV fields
    static string EscapeCsv(string s)
    {
        if (s == null) return "";
        if (s.Contains('"') || s.Contains(',') || s.Contains('\n') || s.Contains('\r'))
            return $"\"{s.Replace("\"", "\"\"")}\"";
        return s;
    }

    // Write CSV file
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine("Index,LanguageId,Name");
        int[] languageIds = postscriptNames.GetAllLanguageIds();
        string[] strings = postscriptNames.GetAllStrings();

        for (int i = 0; i < languageIds.Length; i++)
        {
            string name = strings[i] ?? "";
            writer.WriteLine($"{i},{languageIds[i]},{EscapeCsv(name)}");
        }

        if (languageIds.Length == 0)
        {
            writer.WriteLine("0,,<none>");
        }
    }

    // Summary output
    Console.WriteLine($"Loaded font: {font.FontName} ({font.NumGlyphs} glyphs). Postscript names written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
