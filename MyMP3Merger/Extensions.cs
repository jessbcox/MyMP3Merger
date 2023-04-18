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

        public static string AppendDelimited(this string pi_sUseString, string pi_AddString, string pi_Delimiter)
        {

            string m_Result = pi_sUseString;
            if (m_Result.NoNull().Trim().Length > 0 && pi_AddString.NoNull() != "")
            {
                m_Result = m_Result + pi_Delimiter + pi_AddString;
            }
            else if (m_Result.NoNull().Trim().Length == 0 && pi_AddString.NoNull() != "")
            {
                m_Result = pi_AddString;
            }
            return m_Result;
        }

        public static string NoNull(this string pi_UseString)
        {
            if (pi_UseString != null)
            {
                return pi_UseString;
            }
            else
            {
                return "";
            }
        }
    }
}
