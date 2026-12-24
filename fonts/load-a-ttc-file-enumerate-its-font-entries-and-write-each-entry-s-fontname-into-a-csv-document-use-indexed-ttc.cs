using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input TTC (using a single TTF as placeholder)
            string inputPath = @"samples/Montserrat-Regular.ttf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare output CSV path
            string outputPath = @"output/fonts.csv";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create FontFileDefinition for the input file
            var fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));

            // Create FontDefinition for a (potential) TTC using an array of definitions
            var fontDef = new FontDefinition(FontType.TTF, new[] { fileDef });

            // Open the font (or collection)
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Write CSV header
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine("Index,FontName");
                // Since we have only one entry, index is 0
                writer.WriteLine($"0,\"{font.FontName}\"");
            }

            Console.WriteLine($"Processed 1 font(s). Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
