using System.Collections.Generic;
using System.Linq;

namespace MorseCodePics
{
    public static class Extensions
    {
        public static bool[] Combine(this List<bool[]> arrays)
        {
            List<bool> list = new List<bool>();

            list.AddRange(arrays[0]);
            arrays.RemoveAt(0);

            if (arrays.Count > 0)
                foreach (bool[] array in arrays)
                {
                    list.Add(false); //Space between parts of the same letter
                    list.AddRange(array);
                }

            return list.ToArray();
        }

        public static bool[] ToMorse(this string str, bool singleWord)
        {
            str = str.Trim();

            List<bool> list = new List<bool>();

            if (singleWord)
            {
                string word = str;
                list.AddRange(word[0].ToMorse());
                word = word.Substring(1);

                if (word.Length > 0)
                    foreach (char c in word)
                    {
                        list.AddRange(new[] {false, false, false}); //Space between letters of the same word
                        list.AddRange(c.ToMorse());
                    }
            }
            else
            {
                List<string> words = str.Split(' ').ToList();

                list.AddRange(words[0].ToMorse(true));
                words.RemoveAt(0);

                if (words.Count > 0)
                    foreach (string word in words)
                    {
                        list.AddRange(new[] {false, false, false, false, false, false, false}); //Space between words
                        list.AddRange(word.ToMorse(true));
                    }
            }

            return list.ToArray();
        }

        public static bool[] ToMorse(this char c)
        {
            if (AlphabetDictionary.Alphabet.ContainsKey(c))
                return AlphabetDictionary.Alphabet[c];
            
            return new bool[0];
    }

        public static bool HasValue(this string str) => !string.IsNullOrWhiteSpace(str);
  }
}
