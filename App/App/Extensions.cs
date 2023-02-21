using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App
{
  public static class Extensions
  {
    public static bool Contains(this string source, string toCheck, StringComparison comp)
    {
      return source?.IndexOf(toCheck, comp) >= 0;
    }

    public static string DirectoryCheck(this string path)
    {
      DirectoryInfo di = new DirectoryInfo(path);

      if (!di.Exists)
        di.Create();

      return di.FullName;
    }
  }
}
