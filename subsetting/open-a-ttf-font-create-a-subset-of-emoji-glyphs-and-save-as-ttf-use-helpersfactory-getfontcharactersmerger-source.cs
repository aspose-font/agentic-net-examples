using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        string inputPath = "samples/Montserrat-Regular.ttf";
        string outputPath = "output/emoji-subset.ttf";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load primary font
            var primaryDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font primaryFontBase = Font.Open(primaryDef);
            if (primaryFontBase == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }

            TtfFont primaryFont = primaryFontBase as TtfFont;
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Primary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (distinct instance, same file)
            var secondaryDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font secondaryFontBase = Font.Open(secondaryDef);
            if (secondaryFontBase == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }

            TtfFont secondaryFont = secondaryFontBase as TtfFont;
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Secondary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Emoji characters to attempt to subset
            string emojiText = "\U0001F600\U0001F602\U0001F603\U0001F604\U0001F605";

            // Get glyphs for the emoji text from the primary font
            GlyphId[] glyphs = primaryFont.GetGlyphsForText(emojiText) ?? Array.Empty<GlyphId>();

            // Collect Unicode code points that actually exist in the font
            var unicodeSet = new HashSet<uint>();
            if (primaryFont.Encoding != null)
            {
                foreach (var gid in glyphs)
                {
                    if (gid == null) continue;
                    uint code = primaryFont.Encoding.GidToUnicode(gid);
                    if (code != 0)
                        unicodeSet.Add(code);
                }
            }

            uint[] primaryCharCodes = new uint[unicodeSet.Count];
            unicodeSet.CopyTo(primaryCharCodes);

            // No secondary characters
            uint[] secondaryCharCodes = Array.Empty<uint>();

            // Create merger
            var merger = HelpersFactory.GetFontCharactersMerger(primaryFont, secondaryFont);

            // Merge fonts using Unicode code point overload
            TtfFont subsetFont = merger.MergeFonts(primaryCharCodes, secondaryCharCodes, "EmojiSubset");

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Save the subset font as TTF
            subsetFont.Save(outputPath);

            Console.WriteLine($"{subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
