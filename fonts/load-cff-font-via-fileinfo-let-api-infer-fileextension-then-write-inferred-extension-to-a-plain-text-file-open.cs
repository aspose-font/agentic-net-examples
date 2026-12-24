using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/cff_extension.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the CFF font via FileInfo (let API infer the extension)
    var fileDef = new FontFileDefinition(new FileInfo(inputPath));
    var fontDef = new FontDefinition(FontType.CFF, fileDef);
    Font font = Font.Open(fontDef);

    if (font == null)
    {
        Console.Error.WriteLine("Failed to open the font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve the inferred file extension from the retained FontFileDefinition
    string inferredExtension = font.FontDefinition.FileDefinitions[0].FileExtension;

    // Write the inferred extension to the output text file
    File.WriteAllText(outputPath, inferredExtension);

    // Summary output
    Console.WriteLine($"Font \"{font.FontName}\" loaded. Inferred extension: \"{inferredExtension}\". Written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
