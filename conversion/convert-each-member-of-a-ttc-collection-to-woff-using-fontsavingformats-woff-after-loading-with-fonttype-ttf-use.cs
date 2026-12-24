using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Input font files (hard‑coded)
    string[] inputPaths = new[]
    {
        "samples/Montserrat-Bold.ttf",
        "samples/Montserrat-Regular.cff",
        "samples/Montserrat-Regular.otf",
        "samples/Montserrat-Regular.ttf",
        "samples/Montserrat-Regular.woff",
        "samples/Montserrat-Regular.woff2",
        "samples/SourceCodePro-Regular.otf"
    };

    foreach (var inputPath in inputPaths)
    {
        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Determine source extension for FontFileDefinition
        string ext = Path.GetExtension(inputPath).TrimStart('.').ToLowerInvariant();
        FontType fontType;
        string fileExtensionForDefinition;

        switch (ext)
        {
            case "ttf":
            case "otf":
                fontType = FontType.TTF;
                fileExtensionForDefinition = ext;
                break;
            case "woff":
            case "woff2":
                // WOFF/WOFF2 are opened as TTF with explicit extension
                fontType = FontType.TTF;
                fileExtensionForDefinition = ext;
                break;
            case "cff":
                fontType = FontType.CFF;
                fileExtensionForDefinition = ext;
                break;
            default:
                // Unsupported format – skip
                Console.Error.WriteLine($"Unsupported format: {inputPath}");
                continue;
        }

        // Build FontDefinition
        var fontDef = new FontDefinition(
            fontType,
            new FontFileDefinition(fileExtensionForDefinition, new FileSystemStreamSource(inputPath))
        );

        // Open the font
        Font font = Font.Open(fontDef);

        // Prepare output path (convert to WOFF)
        string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".woff";
        string outputPath = Path.Combine("output", outputFileName);

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        // Save as WOFF
        using (FileStream outStream = File.Create(outputPath))
        {
            font.SaveToFormat(outStream, FontSavingFormats.WOFF);
        }

        // Summary
        Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) -> {outputPath}");
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
