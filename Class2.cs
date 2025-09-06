using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Pusula_Talent_Answers
{
    public class Class2
    {
        public static string LongestVowelSubsequenceAsJson(List<string> words)
        {
            if (words == null || words.Count == 0)
            {
                return "[]";
            }

            var results = words.Select(word => new
            {
                word = word,
                sequence = FindLongestVowelSequence(word),
                length = FindLongestVowelSequence(word).Length
            }).ToList();

            return ToJsonArray(results);
        }

        public static string FindLongestVowelSequence(string word, string vowels = "aeiouAEIOU")
        {
            if (string.IsNullOrEmpty(word))
                return "";

            string longestSequence = "";
            string currentSequence = "";

            foreach (char c in word)
            {
                if (vowels.Contains(c))
                {
                    currentSequence += c;
                }
                else
                {
                    if (currentSequence.Length > longestSequence.Length)
                    {
                        longestSequence = currentSequence;
                    }
                    currentSequence = "";
                }
            }

            if (currentSequence.Length > longestSequence.Length)
            {
                longestSequence = currentSequence;
            }

            return longestSequence;
        }

        public static List<VowelSequenceResult> GetVowelSequenceResults(List<string> words, string vowels = "aeiouAEIOU")
        {
            if (words == null)
                return new List<VowelSequenceResult>();

            return words.Select(word => new VowelSequenceResult
            {
                Word = word,
                Sequence = FindLongestVowelSequence(word, vowels),
                Length = FindLongestVowelSequence(word, vowels).Length
            }).ToList();
        }

        public class VowelSequenceResult
        {
            public string Word { get; set; }
            public string Sequence { get; set; }
            public int Length { get; set; }
        }

        private static string ToJsonArray(List<object> list)
        {
            if (list == null || list.Count == 0)
                return "[]";

            StringBuilder sb = new StringBuilder();
            sb.Append("[");

            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0)
                    sb.Append(",");

                var item = list[i];
                sb.Append("{");
                sb.Append($"\"word\":\"{item.GetType().GetProperty("word").GetValue(item)}\",");
                sb.Append($"\"sequence\":\"{item.GetType().GetProperty("sequence").GetValue(item)}\",");
                sb.Append($"\"length\":{item.GetType().GetProperty("length").GetValue(item)}");
                sb.Append("}");
            }

            sb.Append("]");
            return sb.ToString();
        }
    }
}
