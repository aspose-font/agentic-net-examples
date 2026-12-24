using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

string inputPath = "samples/Montserrat-Regular.cff";
if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

string outputPath = "output/Montserrat-Regular_Converted.ttf";
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);
    Font converted = font.Convert(FontType.TTF);
    var ttfFont = (TtfFont)converted;
    ttfFont.FontName = ttfFont.FontName + "_Converted";
    ttfFont.Save(outputPath);
    Console.WriteLine($"Converted font: {ttfFont.FontName}, glyphs: {ttfFont.NumGlyphs}, saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
