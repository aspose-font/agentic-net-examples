using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/tables.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access TtfTables
    if (font is not TtfFont ttfFont)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Get the repository of TrueType tables
    TtfTableRepository tablesRepo = ttfFont.TtfTables;

    // Reflect over the repository to find non-null table properties
    var tableNames = typeof(TtfTableRepository)
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(p => p.GetValue(tablesRepo) != null)
        .Select(p => p.Name)
        .OrderBy(name => name)
        .ToList();

    // Write table names to the output file
    File.WriteAllLines(outputPath, tableNames);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - {tableNames.Count} tables saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
