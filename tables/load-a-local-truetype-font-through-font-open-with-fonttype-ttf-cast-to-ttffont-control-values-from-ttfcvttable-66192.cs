using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/cvt_values.csv";

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    Font font = Font.Open(FontType.TTF, inputPath);
    var ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    var cvtTable = ttfFont.TtfTables?.CvtTable;
    short[] controlValues = cvtTable?.ControlValues;

    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine("Index,Value");
        if (controlValues != null)
        {
            for (int i = 0; i < controlValues.Length; i++)
            {
                writer.WriteLine($"{i},{controlValues[i]}");
            }
        }
    }

    Console.WriteLine($"Font: {ttfFont.FontName}, CVT entries: {controlValues?.Length ?? 0}, saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
