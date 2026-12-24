using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/table_tags.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    if (font is not TtfFont ttfFont)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve table tags from TtfTableRepository
    var repo = ttfFont.TtfTables;
    var tags = new List<string>();
    var repoType = repo.GetType();

    foreach (PropertyInfo prop in repoType.GetProperties(BindingFlags.Instance | BindingFlags.Public))
    {
        object? tableInstance = prop.GetValue(repo);
        if (tableInstance != null)
        {
            PropertyInfo? tagProp = tableInstance.GetType().GetProperty("Tag", BindingFlags.Instance | BindingFlags.Public);
            if (tagProp != null)
            {
                string? tagValue = tagProp.GetValue(tableInstance) as string;
                if (!string.IsNullOrEmpty(tagValue))
                {
                    tags.Add($"{prop.Name}: {tagValue}");
                }
            }
        }
    }

    // Save tags to output file
    File.WriteAllLines(outputPath, tags);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Table tags saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
