using System.Collections.Generic;
using System.IO;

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

    public static string AppendDelimited(this string currentStr, string AddStr, string delimiter)
    {

      string returnStr = currentStr;
      if (returnStr.NoNull().Trim().Length > 0 && AddStr.NoNull() != "")
      {
        returnStr = returnStr + delimiter + AddStr;
      }
      else if (returnStr.NoNull().Trim().Length == 0 && AddStr.NoNull() != "")
      {
        returnStr = AddStr;
      }
      return returnStr;
    }

    public static string NoNull(this string str)
    {
      if (str != null)
      {
        return str;
      }
      else
      {
        return "";
      }
    }

    public static string DirectoryCheck(string path)
    {
      DirectoryInfo di = new DirectoryInfo(path);

      if (!di.Exists)
        di.Create();

      return path;
    }
  }
}
