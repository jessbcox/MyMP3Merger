using System;
using System.Collections;
using System.Collections.Generic;

namespace Magic8BallLib
{
  public static class Magic8BallExtensions
  {
    public static void InitializeList<T>(this T list) where T : IList
    {
      List<string> items = new List<string> { "", "Crochet", "Dishes", "Laundry", "Rimworld" };
      items.ForEach(x => list.Add(x));
    }

    public static bool AddItem<T>(this T list, string item) where T : IList
    {
      if (string.IsNullOrEmpty(item))
        return false;

      list.Add(item);

      return true;
    }

    public static void ClearItems<T>(this T list) where T : IList
    {
      list.Clear();
    }

    public static string SelectItem<T>(this T list) where T : IList
    {
      string choice;

      if (list.Count < 2)
        choice = "Add more items!!!";
      else
      {
        Random r = new Random();

        int index = r.Next(list.Count - 1);

        choice = list[index].ToString();
      }

      return $"You should:{Environment.NewLine}{choice}";
    }
  }
}
