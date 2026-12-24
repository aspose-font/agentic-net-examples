using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/cffInfo.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Retain FontFileDefinition for extension info
            var fileInfo = new FileInfo(inputPath);
            var fileDef = new FontFileDefinition(fileInfo);

            // Build FontDefinition for CFF using the required overload
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(fileInfo.FullName));

            // Open the font
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare information to write
            string info = $"FontName: {font.FontName}{Environment.NewLine}" +
                          $"NumGlyphs: {font.NumGlyphs}{Environment.NewLine}" +
                          $"FileExtension (from FontFileDefinition): {fileDef.FileExtension}";

            // Write to output file
            File.WriteAllText(outputPath, info);

            // Summary to console
            Console.WriteLine($"Loaded CFF font \"{font.FontName}\" with {font.NumGlyphs} glyphs.");
            Console.WriteLine($"File extension reported: {fileDef.FileExtension}");
            Console.WriteLine($"Info written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
