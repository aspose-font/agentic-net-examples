using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

try
{
    // Hard‑coded Morse input (using '/' as separator)
    string morseInput = ".../---/..."; // SOS in Morse

    // Hard‑coded output JSON path
    string outputPath = "output/morse.json";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Simple Morse code map (International Morse Code)
    var morseMap = new Dictionary<string, string>(StringComparer.Ordinal)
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

    // Decode Morse string using '/' as explicit separator
    string DecodeMorse(string input, char separator)
    {
        var parts = input.Split(separator);
        var result = new List<string>();
        foreach (var part in parts)
        {
            if (string.IsNullOrEmpty(part))
            {
                // Empty part indicates a word separator (space)
                result.Add(" ");
                continue;
            }

            if (morseMap.TryGetValue(part, out var letter))
                result.Add(letter);
            else
                result.Add("?"); // unknown pattern
        }

        // Join and replace multiple spaces with single space
        return string.Join(string.Empty, result).Replace("  ", " ").Trim();
    }

    string decodedText = DecodeMorse(morseInput, '/');

    // Prepare JSON content
    var jsonObject = new
    {
        Morse = morseInput,
        Text = decodedText
    };
    string jsonContent = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

    // Write JSON to the output file
    File.WriteAllText(outputPath, jsonContent);

    // Summary output
    Console.WriteLine($"Decoded Morse \"{morseInput}\" to \"{decodedText}\".");
    Console.WriteLine($"Result saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
