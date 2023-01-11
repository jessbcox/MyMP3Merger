using System;
using System.Collections.Generic;
using System.Linq;

namespace WeatherData
{
  public class WeatherDetail
  {
    public DateTime Time { get; }
    public double Temperature { get; }
    public string Description { get; }
    public int WindSpeed { get; }
    public Direction WindDirection { get; }
    public int Humidity { get; }
    public double Barometer { get; }
    public int Visibility { get; }

    private string _Line;
    private int _Offset = 5;

    public WeatherDetail(string line, bool firstLine)
    {
      _Line = line;
      List<string> parts = line.Split(',').ToList();

      if (firstLine)
      {
        parts[0] += parts[1];
        parts.RemoveAt(1);
      }

      parts = parts.Where(x => !x.StartsWith("\"s")).ToList();

      Time = DateTime.Parse(GetPartSubstring(parts[0], "m", 1));
      Temperature = int.Parse(GetPartSubstring(parts[2], "&"));
      Description = GetPartSubstring(parts[3], "~", 1);
      int.TryParse(GetPartSubstring(parts[4], " "), out int windspeed);
      WindSpeed = windspeed;
      //Wind Direction
      Humidity = int.Parse(GetPartSubstring(parts[6], "%"));
      Barometer = double.Parse(GetPartSubstring(parts[7], " "));
      Visibility = int.Parse(GetPartSubstring(parts[8], "&"));
    }

    private string GetPartSubstring(string part, string character, int offsetMod = 0)
    {
      int index = part.IndexOf(character) > -1 ? part.IndexOf(character) : part.Length;

      return part.Substring(_Offset, index - _Offset - offsetMod);
    }
  }
}
