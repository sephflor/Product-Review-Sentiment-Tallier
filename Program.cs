using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Lab_24
{
    internal class Program
    {
        static readonly string[] PositiveKeywords = { "good", "great", "excellent", "amazing", "love", "fantastic", "awesome", "nice", "positive", "satisfied" };
        static readonly string[] NegativeKeywords = { "bad", "terrible", "awful", "hate", "poor", "disappointed", "negative", "worse", "worst", "unsatisfied" };

        static void Main(string[] args)
        {
            var reviews = new List<string>
            {
                "This product is amazing! I love it.",
                "Terrible experience, very disappointed.",
                "It's okay, not great but not bad either.",
                "Fantastic quality, will buy again.",
                "Worst purchase ever. Hate it."
            };

            int positiveCount = 0, negativeCount = 0, neutralCount = 0;

            Console.WriteLine("Per-review sentiment:");
            foreach (var reviewText in reviews)
            {
                var review = new Review(reviewText, PositiveKeywords, NegativeKeywords);
                var sentiment = review.GetSentiment();
                Console.WriteLine($"\"{reviewText}\" => {sentiment}");

                switch (sentiment)
                {
                    case "Positive": positiveCount++; break;
                    case "Negative": negativeCount++; break;
                    default: neutralCount++; break;
                }
            }

            int total = reviews.Count;
            Console.WriteLine("\nTotal statistics:");
            Console.WriteLine($"Positive: {positiveCount} ({(double)positiveCount / total:P1})");
            Console.WriteLine($"Negative: {negativeCount} ({(double)negativeCount / total:P1})");
            Console.WriteLine($"Neutral: {neutralCount} ({(double)neutralCount / total:P1})");
        }
    }

    class Review
    {
        private readonly string _text;
        private readonly string[] _positiveKeywords;
        private readonly string[] _negativeKeywords;
        private readonly List<string> _tokens;

        public Review(string text, string[] positiveKeywords, string[] negativeKeywords)
        {
            _text = text;
            _positiveKeywords = positiveKeywords;
            _negativeKeywords = negativeKeywords;
            _tokens = Tokenize(text);
        }

        private List<string> Tokenize(string text)
        {
            var lower = text.ToLowerInvariant();
            var noPunct = Regex.Replace(lower, @"[^\w\s]", "");
            return noPunct.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        public string GetSentiment()
        {
            int pos = _tokens.Count(t => _positiveKeywords.Contains(t));
            int neg = _tokens.Count(t => _negativeKeywords.Contains(t));
            if (pos > neg) return "Positive";
            if (neg > pos) return "Negative";
            return "Neutral";
        }
    }
}