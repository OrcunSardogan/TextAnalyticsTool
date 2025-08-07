using System.Text.RegularExpressions;
using TextAnalyticsTool.Models;

namespace TextAnalyticsTool.Extensions
{
    public static class StringExtensions
    {
        public static int WordCount(this string text)
        {
            return Regex.Matches(text, @"\b\w+\b").Count;
        }

        public static int SentenceCount(this string text)
        {
            return Regex.Matches(text, @"[.!?]+").Count;
        }

        public static string LongestWord(this string text)
        {
            return Regex.Matches(text, @"\b\w+\b")
                            .Select(m => m.Value)
                            .OrderByDescending(w => w.Length)
                            .FirstOrDefault() ?? "";
        }

        public static string ShortestWord(this string text)
        {
            return Regex.Matches(text, @"\b\w+\b")
                            .Select(m => m.Value)
                            .OrderBy(w => w.Length)
                            .FirstOrDefault() ?? "";
        }

        public static double AverageWordLength(this string text)
        {
            var words = Regex.Matches(text, @"\b\w+\b").Select(m => m.Value);
            return words.Any() ? words.Average(w => w.Length) : 0;
        }

        public static string CleanText(this string text)
        {
            return Regex.Replace(text, @"[^\w\s]", "");
        }

        public static List<WordFrequency> GetWordFrequencies(this string text)
        {
            var words = Regex.Matches(text.ToLower(), @"\b\w+\b").Select(m => m.Value);

            return words.GroupBy(w => w)
                              .Select(g => new WordFrequency { Word = g.Key, Count = g.Count() })
                              .OrderByDescending(f => f.Count)
                              .ToList();
        }

        public static List<WordFrequency> MostFrequentWords(this string text, int top = 5)
        {
            return text.GetWordFrequencies().Take(top).ToList();
        }
    }
}