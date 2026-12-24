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
            // Input font (TTF)
            string inputPath = "samples/Montserrat-Regular.ttf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Create FontFileDefinition using FileSystemStreamSource (extension inferred)
            var fileDef = new FontFileDefinition(new FileSystemStreamSource(inputPath));

            // Create FontDefinition for TTF font
            var fontDef = new FontDefinition(FontType.TTF, fileDef);

            // Open the font
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the inferred file extension from the retained FontFileDefinition
            var retainedFileDef = font.FontDefinition.FileDefinitions?[0];
            string extension = retainedFileDef?.FileExtension ?? "unknown";

            // Output CSV path
            string outputPath = "output/font_extension.csv";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Write CSV header and data
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine("FontName,FileExtension");
                writer.WriteLine($"{font.FontName},{extension}");
            }

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Extension written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
