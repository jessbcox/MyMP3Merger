using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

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

    public static Dictionary<Setting, string> LoadSettings(string parentFolder)
    {
      Dictionary<Setting, string> settings = new Dictionary<Setting, string>();
      FileInfo fi = new FileInfo(Path.Combine(parentFolder, "Meta", "Settings.txt"));

      if (fi.Exists)
      {
        foreach (string line in File.ReadAllLines(fi.FullName).Where(x => x.HasValue()))
        {
          string[] parts = line.Split(':');
          Setting settingName = (Setting)Enum.Parse(typeof(Setting), parts[0].Trim());
          string settingValue = parts[1].Trim();

          settings.Add(settingName, settingValue);
        }
      }

      return settings;
    }

    public static bool ToBool(this string str)
    {
      return Convert.ToBoolean(str);
    }
  }
}
