using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/cvtvalues.bin";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the TrueType font
    Font font = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = (TtfFont)font;

    // Access the CvtTable
    var cvtTable = ttfFont.TtfTables?.CvtTable;
    if (cvtTable == null)
    {
        Console.Error.WriteLine("CvtTable not found in the font.");
        Environment.ExitCode = 1;
        return;
    }

    short[] controlValues = cvtTable.ControlValues ?? Array.Empty<short>();

    // Write control values to binary file
    using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
    using (var bw = new BinaryWriter(fs))
    {
        foreach (short val in controlValues)
        {
            bw.Write(val);
        }
    }

    // Summary output
    Console.WriteLine($"Font: {ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs)");
    Console.WriteLine($"CvtTable values saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
