using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input font files (hard‑coded)
    string[] inputPaths = new string[]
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

        // Determine FontType based on file extension
        string ext = Path.GetExtension(inputPath).ToLowerInvariant();
        FontType fontType = ext switch
        {
            ".ttf" => FontType.TTF,
            ".otf" => FontType.OTF,
            ".cff" => FontType.CFF,
            ".woff" => FontType.TTF,   // WOFF opened as TTF
            ".woff2" => FontType.TTF,  // WOFF2 opened as TTF
            _ => throw new NotSupportedException($"Unsupported extension: {ext}")
        };

        // Create FontDefinition for the source font
        var fontFileDef = new FontFileDefinition(ext.TrimStart('.'), new FileSystemStreamSource(inputPath));
        var fontDef = new FontDefinition(fontType, fontFileDef);

        // Open the font
        Font font = Font.Open(fontDef);

        // Prepare output path (SVG)
        string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".svg";
        string outputPath = Path.Combine("output", outputFileName);

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        // Save to SVG using SaveToFormat
        using (FileStream outStream = File.Create(outputPath))
        {
            font.SaveToFormat(outStream, FontSavingFormats.SVG);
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
