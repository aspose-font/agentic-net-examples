using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.woff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/Montserrat-Regular.woff2";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the WOFF font (treated as TTF type)
    FontDefinition fontDefinition = new FontDefinition(Aspose.Font.FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
    Aspose.Font.Font font = Aspose.Font.Font.Open(fontDefinition);

    // Convert and save to WOFF2
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, Aspose.Font.FontSavingFormats.WOFF2);
    }

    // Summary output
    Console.WriteLine($"Converted '{inputPath}' to '{outputPath}'. Font name: {font.FontName}, glyphs: {font.NumGlyphs}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
