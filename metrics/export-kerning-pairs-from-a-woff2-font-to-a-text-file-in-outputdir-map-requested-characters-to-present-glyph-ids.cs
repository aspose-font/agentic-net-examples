using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Hardcoded paths
    string inputPath = "samples/Montserrat-Regular.woff2";
    string outputPath = "output/kerning.txt";

    // Input file existence check
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font (WOFF2 is opened as TTF with "woff2" extension)
    var font = Font.Open(FontType.TTF, new FileSystemStreamSource(inputPath));

    // Retrieve all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    long exportedCount = 0;
    using (var writer = new StreamWriter(outputPath))
    {
        foreach (var prevId in glyphIds)
        {
            uint prevUnicode = font.Encoding.GidToUnicode(prevId);
            if (prevUnicode == 0) continue; // No Unicode mapping

            foreach (var nextId in glyphIds)
            {
                uint nextUnicode = font.Encoding.GidToUnicode(nextId);
                if (nextUnicode == 0) continue; // No Unicode mapping

                double kerning = font.Metrics.GetKerningValue(prevId, nextId);

                // Retain zero or negative kerning values
                if (kerning <= 0)
                {
                    string prevChar = char.ConvertFromUtf32((int)prevUnicode);
                    string nextChar = char.ConvertFromUtf32((int)nextUnicode);
                    writer.WriteLine($"{prevChar}\t{nextChar}\t{kerning}");
                    exportedCount++;
                }
            }
        }
    }

    Console.WriteLine($"Exported {exportedCount} kerning pairs from \"{font.FontName}\" to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
