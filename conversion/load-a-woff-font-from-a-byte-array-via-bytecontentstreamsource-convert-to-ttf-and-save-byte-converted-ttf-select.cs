using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input WOFF font path (hardcoded)
    string inputPath = "samples/Montserrat-Regular.woff";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Read the WOFF file into a byte array
    byte[] woffData = File.ReadAllBytes(inputPath);

    // Create a ByteContentStreamSource from the byte array
    ByteContentStreamSource byteSource = new ByteContentStreamSource(woffData);

    // Define the font (source is WOFF, read as TTF type with "woff" extension)
    FontDefinition fontDef = new FontDefinition(FontType.TTF, "woff", byteSource);

    // Open the font
    Font font = Font.Open(fontDef);

    // Output path for the converted TTF font
    string outputPath = "output/byte_converted.ttf";

    // Ensure the output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Save the font in TTF format using SaveToFormat
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Print summary
    Console.WriteLine($"Converted '{font.FontName}' ({font.NumGlyphs} glyphs) to TTF at: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
