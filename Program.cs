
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

        // public string? Guess { get; set; }

        public bool IsCorrect(string Guess)
        {
            if (Guess == soltuion)
                return true;

            return false;
        }
        public List<Header> CheckHeaders(Word SentGuess)
        {
            List<Header> Checks = [];
            List<Header> SentHeaders = SentGuess.WordHeaders;
            foreach (var Header in SentHeaders)
            {
                foreach (var MainHeader in MainHeaders)
                {
                    if (MainHeader.GetHeaderValue != null)
                    {
                        Console.WriteLine("Word is correct");
                        Header.SetColor();
                        Checks.Add(Header);
                    }
                }
            }
            return Checks;
        }
        public string GetWordName()
        {
            return soltuion;
        }
    }

    public class Guess(string PlayerGuess)
    {

        public string Word { get; set; } = PlayerGuess;

        public List<GuessHeader>? GuessHeaders { get; }


    }

    public class GuessHeader(string HeaderName, JsonElement HeaderValue)
    {
        private bool color { get; set; } = false;

        public string HeaderName { get; } = HeaderName;

        public JsonElement? HeaderValue { get; } = HeaderValue;



        public void SetColor()
        {
            color = !color;
        }


    }

    public class Header(string HeaderName, JsonElement HeaderValue)
    {
        private bool color { get; set; } = false;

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
        public void SetColor()
        {
            color = !color;
        }
        public Boolean GetColor()
        {
            return color;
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
                    word.WordHeaders.Add(new Header(prop.Name, prop.Value));
                    Console.WriteLine($"{prop.Name},{prop.Value}");
                }
            }
        }
        Console.WriteLine(words[0].WordHeaders[1].GetHeaderName());
        Console.WriteLine(words.Count());
        Random rand = new Random();
        int RandomSelection = rand.Next(0, words.Count());
        Console.WriteLine(RandomSelection);
        MainWord SoltuionWord = new MainWord(words[RandomSelection].WordName, words[RandomSelection].WordHeaders);
        Console.WriteLine(SoltuionWord.GetWordName());
        Console.WriteLine("Please enter a guess");
        string? UserInput = Console.ReadLine();
        Word UserGuess = null;
        foreach (var word in words)
        {
            if (UserInput == word.WordName)
            {
                UserGuess = word;
                break;
            }
        }
        if (UserGuess == null)
        {
            Console.WriteLine("There is no such words");
            return;
        }
        Console.WriteLine(UserGuess.WordName);
        if (UserGuess != null)
        {
            while (!SoltuionWord.IsCorrect(UserGuess.WordName))
            {
                Console.WriteLine("Incorrect");
                SoltuionWord.CheckHeaders(UserGuess);
                foreach (var header in UserGuess.WordHeaders)
                {
                    Console.WriteLine($"The header {header.GetHeaderName()} is :{header.GetColor()} They are/are not:{header.GetHeaderValue()}");
                }

                Console.WriteLine("Enter Another Guess");
                UserInput = Console.ReadLine();
                foreach (var word in words)
                {
                    if (UserInput == word.WordName)
                    {
                        UserGuess = word;
                        break;
                    }
                }
                if (UserGuess == null)
                {
                    Console.WriteLine("There is no such word");
                    return;
                }
            }

        }
        Console.WriteLine("You Won!");



    }
}
