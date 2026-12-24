using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Input font files (available in the sample set)
            string primaryPath = "samples/Montserrat-Regular.ttf";
            string secondaryPath = "samples/SourceCodePro-Regular.otf";

            // Verify input files exist
            if (!File.Exists(primaryPath))
            {
                Console.Error.WriteLine($"File not found: {primaryPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(secondaryPath))
            {
                Console.Error.WriteLine($"File not found: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Open primary font (TrueType)
            Font primaryFont = Font.Open(FontType.TTF, new FileSystemStreamSource(primaryPath));
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Open secondary font (OpenType, opened as TTF)
            Font secondaryFont = Font.Open(FontType.TTF, new FileSystemStreamSource(secondaryPath));
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont
            TtfFont primaryTtf = primaryFont as TtfFont;
            TtfFont secondaryTtf = secondaryFont as TtfFont;
            if (primaryTtf == null || secondaryTtf == null)
            {
                Console.Error.WriteLine("One of the fonts could not be cast to TtfFont.");
                Environment.ExitCode = 1;
                return;
            }

            // Obtain the characters merger helper
            var merger = HelpersFactory.GetFontCharactersMerger(primaryTtf, secondaryTtf);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Define character sets to merge (example Unicode code points)
            uint[] primaryCharCodes = new uint[] { (uint)'A', (uint)'B', (uint)'C' };
            uint[] secondaryCharCodes = new uint[] { (uint)'Ω', (uint)'Ψ' };

            // Perform the merge, providing a new font name
            TtfFont mergedFont = merger.MergeFonts(primaryCharCodes, secondaryCharCodes, "MergedFont");
            if (mergedFont == null)
            {
                Console.Error.WriteLine("Font merging failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare output path
            string outputPath = "output/merged_type1.ttf";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save the merged TrueType font
            mergedFont.Save(outputPath);

            // Summary
            Console.WriteLine($"Merged font saved to {outputPath}. Glyph count: {mergedFont.NumGlyphs}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
