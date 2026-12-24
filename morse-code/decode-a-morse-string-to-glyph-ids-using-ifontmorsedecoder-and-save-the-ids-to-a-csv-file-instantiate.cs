using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/morse_ids.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Morse code input (hardcoded)
            string morseInput = "... --- ... / .- .-."; // SOS / A R

            // Morse to character mapping
            var morseMap = new Dictionary<string, char>
            {
                {".-", 'A'}, {"-...", 'B'}, {"-.-.", 'C'}, {"-..", 'D'},
                {".", 'E'}, {"..-.", 'F'}, {"--.", 'G'}, {"....", 'H'},
                {"..", 'I'}, {".---", 'J'}, {"-.-", 'K'}, {".-..", 'L'},
                {"--", 'M'}, {"-.", 'N'}, {"---", 'O'}, {".--.", 'P'},
                {"--.-", 'Q'}, {".-.", 'R'}, {"...", 'S'}, {"-", 'T'},
                {"..-", 'U'}, {"...-", 'V'}, {".--", 'W'}, {"-..-", 'X'},
                {"-.--", 'Y'}, {"--..", 'Z'},
                {"-----", '0'}, {".----", '1'}, {"..---", '2'}, {"...--", '3'},
                {"....-", '4'}, {".....", '5'}, {"-....", '6'}, {"--...", '7'},
                {"---..", '8'}, {"----.", '9'}
            };

            // Decode Morse to plain text (space between words)
            var decodedChars = new List<char>();
            string[] wordTokens = morseInput.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var wordToken in wordTokens)
            {
                string trimmedWord = wordToken.Trim();
                if (trimmedWord.Length == 0) continue;
                string[] letterTokens = trimmedWord.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var lt in letterTokens)
                {
                    if (morseMap.TryGetValue(lt, out char ch))
                    {
                        decodedChars.Add(ch);
                    }
                }
                // Add space to separate words
                decodedChars.Add(' ');
            }
            // Remove trailing space if present
            if (decodedChars.Count > 0 && decodedChars[decodedChars.Count - 1] == ' ')
                decodedChars.RemoveAt(decodedChars.Count - 1);

            // Prepare CSV lines
            var csvLines = new List<string>();
            foreach (char ch in decodedChars)
            {
                if (ch == ' ')
                {
                    csvLines.Add($"{ch},");
                    continue;
                }

                string glyphIdStr = string.Empty;
                if (font.Encoding != null)
                {
                    var gid = font.Encoding.UnicodeToGid(ch);
                    if (gid != null)
                    {
                        glyphIdStr = gid.ToString();
                    }
                }
                else
                {
                    GlyphId[] gids = font.GetGlyphsForText(ch.ToString());
                    if (gids != null && gids.Length > 0 && gids[0] != null)
                    {
                        glyphIdStr = gids[0].ToString();
                    }
                }

                csvLines.Add($"{ch},{glyphIdStr}");
            }

            // Write CSV file
            File.WriteAllLines(outputPath, csvLines);

            // Summary output
            Console.WriteLine($"Decoded {decodedChars.Count} characters, saved CSV to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
