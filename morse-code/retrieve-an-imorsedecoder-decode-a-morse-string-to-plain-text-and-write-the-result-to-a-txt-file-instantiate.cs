using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

class SimpleMorseDecoder
{
    private static readonly Dictionary<string, string> _morseMap = new()
    {
        { ".-", "A" }, { "-...", "B" }, { "-.-.", "C" }, { "-..", "D" },
        { ".", "E" }, { "..-.", "F" }, { "--.", "G" }, { "....", "H" },
        { "..", "I" }, { ".---", "J" }, { "-.-", "K" }, { ".-..", "L" },
        { "--", "M" }, { "-.", "N" }, { "---", "O" }, { ".--.", "P" },
        { "--.-", "Q" }, { ".-.", "R" }, { "...", "S" }, { "-", "T" },
        { "..-", "U" }, { "...-", "V" }, { ".--", "W" }, { "-..-", "X" },
        { "-.--", "Y" }, { "--..", "Z" },
        { "-----", "0" }, { ".----", "1" }, { "..---", "2" }, { "...--", "3" },
        { "....-", "4" }, { ".....", "5" }, { "-....", "6" }, { "--...", "7" },
        { "---..", "8" }, { "----.", "9" },
        { ".-.-.-", "." }, { "--..--", "," }, { "..--..", "?" }, { ".----.", "'" },
        { "-.-.--", "!" }, { "-..-.", "/" }, { "-.--.", "(" }, { "-.--.-", ")" },
        { ".-...", "&" }, { "---...", ":" }, { "-.-.-.", ";" }, { "-...-", "=" },
        { ".-.-.", "+" }, { "-....-", "-" }, { "..--.-", "_" }, { ".-..-.", "\"" },
        { "...-..-", "$" }, { ".--.-.", "@" }
    };

    public string Decode(string morse)
    {
        if (string.IsNullOrWhiteSpace(morse))
            return string.Empty;

        var words = morse.Trim().Split(new string[] { "   " }, StringSplitOptions.None);
        var decodedWords = new List<string>();

        foreach (var word in words)
        {
            var letters = word.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var decodedLetters = new List<string>();
            foreach (var letter in letters)
            {
                if (_morseMap.TryGetValue(letter, out var plain))
                    decodedLetters.Add(plain);
                else
                    decodedLetters.Add("?");
            }
            decodedWords.Add(string.Join(string.Empty, decodedLetters));
        }

        return string.Join(" ", decodedWords);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Default paths
            string inputFontPath = "samples/SourceCodePro-Regular.otf";
            string outputTextPath = "output/morse.txt";

            // Verify input font exists
            if (!File.Exists(inputFontPath))
            {
                Console.Error.WriteLine($"File not found: {inputFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Open the font
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputFontPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Morse decoding
            var decoder = new SimpleMorseDecoder();
            string morseInput = "... --- ...   .- .-."; // SOS AR
            string plainText = decoder.Decode(morseInput);

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputTextPath)!);

            // Write decoded text
            File.WriteAllText(outputTextPath, plainText);

            // Summary
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Morse input: \"{morseInput}\"");
            Console.WriteLine($"Decoded text: \"{plainText}\"");
            Console.WriteLine($"Output written to: {outputTextPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
