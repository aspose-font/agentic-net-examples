using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.woff";
    string outputPath = "output/byte_woff.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Read WOFF file into byte array
    byte[] woffBytes = File.ReadAllBytes(inputPath);

    // Create stream source from byte array
    ByteContentStreamSource byteSource = new ByteContentStreamSource(woffBytes);

    // Define font file definition with correct source extension
    FontFileDefinition fileDef = new FontFileDefinition("woff", byteSource);

    // Create font definition (WOFF is opened as TTF type)
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Save the font as TTF using explicit format
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary output
    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to TTF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
