
using System.Reflection;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Microsoft.VisualBasic;

namespace Guess;

public class Program
{

    public class MainWord(string Word, List<Header> Headers)
    {
        private string soltuion = Word;

        private List<Header> MainHeaders = Headers;

        public string? Guess { get; set; }

        public bool IsCorrect()
        {
            if (Guess == soltuion)
                return true;

            return false;
        }
        public List<GuessHeader> CheckHeaders(Guess SentGuess)
        {
            List<GuessHeader> Checks = [];
            List<GuessHeader> SentHeaders = SentGuess.GuessHeaders;
            foreach (var Header in SentHeaders)
            {
                foreach (var MainHeader in MainHeaders)
                {
                    if (MainHeader.GetHeaderValue != null)
                    {
                        Header.SetColor();
                        Checks.Add(Header);
                    }
                }
            }
            return Checks;
        }
    }

    public class Guess(string PlayerGuess)
    {

        public string Word { get; set; } = PlayerGuess;

        public List<GuessHeader>? GuessHeaders { get; }


    }

    public class GuessHeader(string HeaderName, string HeaderValue)
    {
        private bool color { get; set; } = false;

        public string HeaderName { get; } = HeaderName;

        public string HeaderValue { get; } = HeaderValue;



        public void SetColor()
        {
            color = !color;
        }


    }

    public class Header(string HeaderName, JsonElement HeaderValue)
    {
        private string? HeaderName { get; set; } = HeaderName;

        private JsonElement? HeaderValue { get; set; } = HeaderValue;

        public void SetHeaderName(string NewHeaderName)
        {
            HeaderName = NewHeaderName;
        }
        public void SetHeaderValue(JsonElement NewHeaderValue)
        {
            HeaderValue = NewHeaderValue;
        }

        public string GetHeaderName()
        {
            if (HeaderName == null)
                return "No Header Name";
            return HeaderName;
        }
        public JsonElement GetHeaderValue()
        {
            return (JsonElement)HeaderValue;
        }

    }

    public class Word()
    {
        public string WordName { get; set; }

        public JsonElement WordHeadersProxy { get; set; }

        public List<Header> WordHeaders { get; set; } = [];

    }

    public static void Main()
    {
        // Console.WriteLine("Please enter your first guess");

        // string PlayerAnswer = Console.ReadLine();

        // Guess PlayerGuess = new Guess(PlayerAnswer);
        string json = File.ReadAllText("Words.json");

        List<Word>? words = JsonSerializer.Deserialize<List<Word>>(json);
        foreach (var word in words)
        {
            Console.WriteLine($"{word.WordName} {word.WordHeadersProxy}");
            if (word.WordHeadersProxy.ValueKind == JsonValueKind.Object)
            {
                foreach (JsonProperty prop in word.WordHeadersProxy.EnumerateObject())
                {
                    word.WordHeaders.Add(new Header(prop.Name,prop.Value));
                    Console.WriteLine($"{prop.Name},{prop.Value}");
                }
            }
        }
        Console.WriteLine(words[0].WordHeaders[1].GetHeaderName());


    }
}
