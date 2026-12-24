using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        // Hard‑coded input and output paths
        string inputPath = "samples/Montserrat-Regular.ttf";
        string outputPath = "output/subset-ligatures.ttf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load primary font
            var fdPrimary = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font fontPrimary = Font.Open(fdPrimary);
            if (fontPrimary == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }
            var ttfPrimary = fontPrimary as TtfFont;
            if (ttfPrimary == null)
            {
                Console.Error.WriteLine("Primary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (separate instance of the same file)
            var fdSecondary = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font fontSecondary = Font.Open(fdSecondary);
            if (fontSecondary == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }
            var ttfSecondary = fontSecondary as TtfFont;
            if (ttfSecondary == null)
            {
                Console.Error.WriteLine("Secondary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Define ligature characters to keep (ﬁ, ﬂ)
            string ligatures = "ﬁﬂ";
            uint[] ligatureCodes = new uint[ligatures.Length];
            for (int i = 0; i < ligatures.Length; i++)
            {
                ligatureCodes[i] = (uint)char.ConvertToUtf32(ligatures, i);
            }

            // Obtain the merger helper
            var merger = HelpersFactory.GetFontCharactersMerger(ttfPrimary, ttfSecondary);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Merge fonts using only the selected ligature Unicode codes; second set empty
            TtfFont subsetFont = merger.MergeFonts(ligatureCodes, new uint[0], "SubsetLigatures");
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Font merging failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font as TTF
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Subset font created: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
