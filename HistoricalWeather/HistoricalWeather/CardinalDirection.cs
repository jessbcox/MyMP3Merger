using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HistoricalWeather
{
  public static class CardinalDirection
  {
    public static Direction North = new Direction("North", "N", 348.5, 11.5);
    public static Direction NorthNorthEast = new Direction("North-NorthEast", "NNE", 11.5, 33.5);
    public static Direction NorthEast = new Direction("NorthEast", "NE", 33.5, 56.5);
    public static Direction EastNorthEast = new Direction("East-NorthEast", "ENE", 56.5, 78.5);
    public static Direction East = new Direction("East", "E", 78.5, 101.5);
    public static Direction EastSouthEast = new Direction("East-SouthEast", "ESE", 101.5, 123.5);
    public static Direction SouthEast = new Direction("SouthEast", "SE", 123.5, 146.5);
    public static Direction SouthSouthEast = new Direction("South-SouthEast", "SSE", 146.5, 168.5);
    public static Direction South = new Direction("South", "S", 168.5, 191.5);
    public static Direction SouthSouthWest = new Direction("South-SouthWest", "SSW", 191.5, 213.5);
    public static Direction SouthWest = new Direction("SouthWest", "SW", 213.5, 236.5);
    public static Direction WestSouthWest = new Direction("West-SouthWest", "WSW", 236.5, 258.5);
    public static Direction West = new Direction("West", "W", 258.5, 281.5);
    public static Direction WestNorthWest = new Direction("West-NorthWest", "WNW", 281.5, 303.5);
    public static Direction NorthWest = new Direction("NorthWest", "NW", 303.5, 326.5);
    public static Direction NorthNorthWest = new Direction("North-NorthWest", "NNW", 326.5, 348.5);

    private static List<Direction> directions = new List<Direction> { North, NorthNorthEast, NorthEast, EastNorthEast, East, EastSouthEast, SouthEast, SouthSouthEast, South, SouthSouthWest, SouthWest, WestSouthWest, West, WestNorthWest, NorthWest, NorthNorthWest };

    public static Direction GetDirection(double degrees)
    {
      if (degrees > North.Lower || degrees < North.Upper)
        return North;

      return directions.First(x => degrees > x.Lower & degrees < x.Upper);
    }
  }

  public class Direction
  {
    public readonly string Name;
    public string Abbreviation;
    public readonly double Lower;
    public readonly double Upper;

    public Direction (string name, string abbr, double lower, double upper)
    {
      Name = name;
      Abbreviation = abbr;
      Lower = lower;
      Upper = upper;
    }
  }
}
