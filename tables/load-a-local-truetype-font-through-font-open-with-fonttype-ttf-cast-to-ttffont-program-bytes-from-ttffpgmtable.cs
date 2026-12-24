using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Default input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fpgm.bin";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont to access TrueType specific tables
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Try to get the Fpgm table program bytes
    byte[] programBytes = null;
    var fpgmTable = ttfFont.TtfTables?.FpgmTable;
    if (fpgmTable != null)
    {
        // The FpgmTable is expected to expose a Program property containing the byte array
        // Use reflection as a fallback if the property is not directly accessible
        var progProp = fpgmTable.GetType().GetProperty("Program");
        if (progProp != null)
        {
            programBytes = progProp.GetValue(fpgmTable) as byte[];
        }
    }

    // If Fpgm table not available, try the Prep table
    if (programBytes == null || programBytes.Length == 0)
    {
        var prepTable = ttfFont.TtfTables?.PrepTable;
        if (prepTable != null)
        {
            var progProp = prepTable.GetType().GetProperty("Program");
            if (progProp != null)
            {
                programBytes = progProp.GetValue(prepTable) as byte[];
            }
        }
    }

    // Write the program bytes if we obtained any
    if (programBytes != null && programBytes.Length > 0)
    {
        File.WriteAllBytes(outputPath, programBytes);
        Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) - program table saved to {outputPath}");
    }
    else
    {
        Console.Error.WriteLine("No program table (Fpgm or Prep) found in the font.");
        Environment.ExitCode = 1;
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
