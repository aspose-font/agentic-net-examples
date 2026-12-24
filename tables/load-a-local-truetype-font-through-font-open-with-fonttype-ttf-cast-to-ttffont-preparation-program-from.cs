using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    // Input and output paths (hard‑coded)
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPrepPath = "output/prep.bin";
    string outputFpgmPath = "output/fpgm.bin";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directories exist
    Directory.CreateDirectory(Path.GetDirectoryName(outputPrepPath)!);
    Directory.CreateDirectory(Path.GetDirectoryName(outputFpgmPath)!);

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

    // Access PrepTable and FpgmTable
    var prepTable = ttfFont.TtfTables.PrepTable;
    var fpgmTable = ttfFont.TtfTables.FpgmTable;

    // Save PrepTable program if available
    if (prepTable != null && prepTable.Program != null)
    {
        File.WriteAllBytes(outputPrepPath, prepTable.Program);
        Console.WriteLine($"Prep program saved to {outputPrepPath} ({prepTable.Program.Length} bytes).");
    }
    else
    {
        Console.WriteLine("PrepTable not available or contains no program data.");
    }

    // Save FpgmTable program if available
    if (fpgmTable != null && fpgmTable.Program != null)
    {
        File.WriteAllBytes(outputFpgmPath, fpgmTable.Program);
        Console.WriteLine($"Fpgm program saved to {outputFpgmPath} ({fpgmTable.Program.Length} bytes).");
    }
    else
    {
        Console.WriteLine("FpgmTable not available or contains no program data.");
    }

    // Summary of loaded font
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) loaded successfully.");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
