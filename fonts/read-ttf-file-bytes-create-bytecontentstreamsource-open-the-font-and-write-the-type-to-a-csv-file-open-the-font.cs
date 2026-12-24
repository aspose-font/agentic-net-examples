using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fontinfo.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Read font bytes and create a ByteContentStreamSource
    byte[] fontBytes = File.ReadAllBytes(inputPath);
    var byteSource = new ByteContentStreamSource(fontBytes);

    // Create FontFileDefinition (retain for later FileExtension access)
    var fileDef = new FontFileDefinition("ttf", byteSource);

    // Create FontDefinition using TTF FontType
    var fontDef = new FontDefinition(FontType.TTF, fileDef);

    // Open the font
    Font font = Font.Open(fontDef);

    // Prepare CSV content
    string header = "FontName,FontType,FileExtension";
    string line = $"{font.FontName},{font.FontType},{fileDef.FileExtension}";
    string csvContent = $"{header}\n{line}";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Write CSV file
    File.WriteAllText(outputPath, csvContent);

    // Summary output
    Console.WriteLine($"Processed {inputPath}: FontName={font.FontName}, FontType={font.FontType}, FileExtension={fileDef.FileExtension}, CSV={outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
