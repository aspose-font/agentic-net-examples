using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Default input and output paths
            string inputFontPath = "samples/Montserrat-Regular.cff";
            string outputJsonPath = "output/morse_ids.json";

            // Verify input file exists
            if (!File.Exists(inputFontPath))
            {
                Console.Error.WriteLine($"File not found: {inputFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputJsonPath));

            // Open the font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputFontPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Simple Morse code dictionary (letters and digits)
            var morseMap = new Dictionary<string, char>
            {
                { ".-", 'A' }, { "-...", 'B' }, { "-.-.", 'C' }, { "-..", 'D' },
                { ".", 'E' }, { "..-.", 'F' }, { "--.", 'G' }, { "....", 'H' },
                { "..", 'I' }, { ".---", 'J' }, { "-.-", 'K' }, { ".-..", 'L' },
                { "--", 'M' }, { "-.", 'N' }, { "---", 'O' }, { ".--.", 'P' },
                { "--.-", 'Q' }, { ".-.", 'R' }, { "...", 'S' }, { "-", 'T' },
                { "..-", 'U' }, { "...-", 'V' }, { ".--", 'W' }, { "-..-", 'X' },
                { "-.--", 'Y' }, { "--..", 'Z' },
                { "-----", '0' }, { ".----", '1' }, { "..---", '2' }, { "...--", '3' },
                { "....-", '4' }, { ".....", '5' }, { "-....", '6' }, { "--...", '7' },
                { "---..", '8' }, { "----.", '9' }
            };

            // Morse string to decode (dots, dashes, and spaces as separators)
            string morseString = "... --- ..."; // SOS

            // Decode Morse to characters
            var characters = new List<char>();
            foreach (var token in morseString.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (morseMap.TryGetValue(token, out char ch))
                {
                    characters.Add(ch);
                }
                else
                {
                    // Unknown token, skip
                }
            }

            // Convert characters to glyph IDs using the font's encoding
            var glyphIds = new List<GlyphId>();
            if (font.Encoding != null)
            {
                foreach (char ch in characters)
                {
                    GlyphId gid = font.Encoding.UnicodeToGid(ch);
                    if (gid != null)
                    {
                        glyphIds.Add(gid);
                    }
                }
            }

            // Prepare string representations for JSON
            var glyphIdStrings = new string[glyphIds.Count];
            for (int i = 0; i < glyphIds.Count; i++)
            {
                glyphIdStrings[i] = glyphIds[i].ToString();
            }

            // Serialize to JSON and write to file
            string json = JsonSerializer.Serialize(glyphIdStrings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputJsonPath, json);

            // Summary output
            Console.WriteLine($"Decoded {glyphIds.Count} glyph IDs from Morse string using font \"{font.FontName}\". Saved to {outputJsonPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
