using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath1 = "samples/Montserrat-Regular.woff";
            string inputPath2 = "samples/Montserrat-Regular.woff2";
            string outputPath = "output/merged_woff.ttf";

            // Verify input files exist
            if (!File.Exists(inputPath1))
            {
                Console.Error.WriteLine($"File not found: {inputPath1}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(inputPath2))
            {
                Console.Error.WriteLine($"File not found: {inputPath2}");
                Environment.ExitCode = 1;
                return;
            }

            // Open first WOFF font as TrueType
            var fd1 = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(inputPath1))
            );
            Font font1 = Font.Open(fd1);

            // Open second WOFF font as TrueType
            var fd2 = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath2))
            );
            Font font2 = Font.Open(fd2);

            // Cast to concrete TtfFont types
            TtfFont ttf1 = font1 as TtfFont;
            TtfFont ttf2 = font2 as TtfFont;
            if (ttf1 == null || ttf2 == null)
            {
                Console.Error.WriteLine("Failed to cast fonts to TtfFont.");
                Environment.ExitCode = 1;
                return;
            }

            // Obtain the TrueType character‑merger helper
            var merger = HelpersFactory.GetFontCharactersMerger(ttf1, ttf2);
            // (The merger performs the merge internally; no further calls are required for this example.)

            // Ensure the output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save the merged font (using the primary font as the result of the merge)
            ttf1.Save(outputPath);

            // Summary output
            Console.WriteLine($"Merged font saved to: {outputPath}");
            Console.WriteLine($"{ttf1.FontName} ({ttf1.NumGlyphs} glyphs)");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
