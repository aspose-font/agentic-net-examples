using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using Aspose.Font.Renderers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath1 = "samples/Montserrat-Regular.ttf";
            string inputPath2 = "samples/Montserrat-Regular.woff";
            string outputPath = "output/report.xml";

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

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load first TrueType font (TTF)
            var fd1 = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath1));
            Font font1 = Font.Open(fd1);
            if (font1 == null)
            {
                Console.Error.WriteLine("Failed to open first font.");
                Environment.ExitCode = 1;
                return;
            }
            var ttf1 = font1 as TtfFont;
            if (ttf1 == null)
            {
                Console.Error.WriteLine("First font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load second TrueType font (WOFF treated as TTF)
            var fd2 = new FontDefinition(FontType.TTF, "woff", new FileSystemStreamSource(inputPath2));
            Font font2 = Font.Open(fd2);
            if (font2 == null)
            {
                Console.Error.WriteLine("Failed to open second font.");
                Environment.ExitCode = 1;
                return;
            }
            var ttf2 = font2 as TtfFont;
            if (ttf2 == null)
            {
                Console.Error.WriteLine("Second font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Define explicit character selections (no overlap)
            string primaryChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string secondaryChars = "abcdefghijklmnopqrstuvwxyz";

            uint[] primaryCodes = primaryChars.Select(c => (uint)c).ToArray();
            uint[] secondaryCodes = secondaryChars.Select(c => (uint)c).ToArray();

            // Obtain merger and merge fonts
            var merger = HelpersFactory.GetFontCharactersMerger(ttf1, ttf2);
            TtfFont mergedFont = merger.MergeFonts(primaryCodes, secondaryCodes, "MergedFont");

            if (mergedFont == null)
            {
                Console.Error.WriteLine("Font merging failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Build simple XML inspection report
            var report = new XElement("FontReport",
                new XElement("MergedFontName", mergedFont.FontName ?? string.Empty),
                new XElement("GlyphCount", mergedFont.NumGlyphs),
                new XElement("OutputPath", outputPath)
            );

            // Save report
            report.Save(outputPath);

            // Summary output
            Console.WriteLine($"Merged font '{mergedFont.FontName}' with {mergedFont.NumGlyphs} glyphs. Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
