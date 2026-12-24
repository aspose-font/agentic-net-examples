using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;
using Aspose.Font;

try
{
    string inputPath = "samples/Montserrat-Regular.woff2";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Open WOFF2 font
    FontDefinition fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    string family = font.FontFamily;
    string outputPath = "output/fontFamily.txt";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Write family name to file
    File.WriteAllText(outputPath, family ?? string.Empty);

    Console.WriteLine($"Font family: {family ?? "(none)"}");
    Console.WriteLine($"Written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
