using System.Collections.Generic;

namespace MyMP3Merger
{
    public static class Extensions
    {
        public static bool HasValue(this string str)
        {
            return !string.IsNullOrWhiteSpace(str);
        }

        public static string[] Split(this string str, string delimiter)
        {
            List<string> parts = new List<string>();
            string newStr = str;
            int index = newStr.IndexOf(delimiter);

            do
            {
                parts.Add(newStr.Substring(0, index));
                newStr = newStr.Substring(index + 3);
                index = newStr.IndexOf(delimiter);
            } while (index > -1);

            parts.Add(newStr);

            return parts.ToArray();
        }
    }
}
