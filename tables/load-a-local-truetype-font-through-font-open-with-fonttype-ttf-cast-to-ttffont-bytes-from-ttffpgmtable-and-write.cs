using System;
using System.IO;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fpgm_bytes.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Attempt to get the FpgmTable program bytes, fallback to PrepTable
    byte[] programBytes = null;
    var fpgmTable = ttfFont.TtfTables?.FpgmTable;
    if (fpgmTable != null)
    {
        PropertyInfo progProp = fpgmTable.GetType().GetProperty("Program", BindingFlags.Public | BindingFlags.Instance);
        if (progProp != null && progProp.PropertyType == typeof(byte[]))
        {
            programBytes = progProp.GetValue(fpgmTable) as byte[];
        }
    }

    if (programBytes == null)
    {
        var prepTable = ttfFont.TtfTables?.PrepTable;
        if (prepTable != null)
        {
            PropertyInfo progProp = prepTable.GetType().GetProperty("Program", BindingFlags.Public | BindingFlags.Instance);
            if (progProp != null && progProp.PropertyType == typeof(byte[]))
            {
                programBytes = progProp.GetValue(prepTable) as byte[];
            }
        }
    }

    if (programBytes == null)
    {
        Console.Error.WriteLine("Neither FpgmTable nor PrepTable program data could be retrieved.");
        Environment.ExitCode = 1;
        return;
    }

    // Write byte count to output file
    string resultText = $"Program byte count: {programBytes.Length}";
    File.WriteAllText(outputPath, resultText);

    // Summary output
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) - {resultText} written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
