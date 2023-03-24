using System;
using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WeatherDataLib;

namespace HistoricalWeather.Test
{
  [TestClass]
  public class UnitTest1
  {
    [TestMethod]
    public void DirectionFromDegrees()
    {
      Assert.IsTrue(CardinalDirection.GetDirection(355) == CardinalDirection.North);
      Assert.IsTrue(CardinalDirection.GetDirection(5) == CardinalDirection.North);
      Assert.IsTrue(CardinalDirection.GetDirection(20) == CardinalDirection.NorthNorthEast);
      Assert.IsTrue(CardinalDirection.GetDirection(45) == CardinalDirection.NorthEast);
      Assert.IsTrue(CardinalDirection.GetDirection(60) == CardinalDirection.EastNorthEast);
      Assert.IsTrue(CardinalDirection.GetDirection(90) == CardinalDirection.East);
      Assert.IsTrue(CardinalDirection.GetDirection(115) == CardinalDirection.EastSouthEast);
      Assert.IsTrue(CardinalDirection.GetDirection(135) == CardinalDirection.SouthEast);
      Assert.IsTrue(CardinalDirection.GetDirection(155) == CardinalDirection.SouthSouthEast);
      Assert.IsTrue(CardinalDirection.GetDirection(180) == CardinalDirection.South);
      Assert.IsTrue(CardinalDirection.GetDirection(200) == CardinalDirection.SouthSouthWest);
      Assert.IsTrue(CardinalDirection.GetDirection(220) == CardinalDirection.SouthWest);
      Assert.IsTrue(CardinalDirection.GetDirection(245) == CardinalDirection.WestSouthWest);
      Assert.IsTrue(CardinalDirection.GetDirection(265) == CardinalDirection.West);
      Assert.IsTrue(CardinalDirection.GetDirection(290) == CardinalDirection.WestNorthWest);
      Assert.IsTrue(CardinalDirection.GetDirection(310) == CardinalDirection.NorthWest);
      Assert.IsTrue(CardinalDirection.GetDirection(330) == CardinalDirection.NorthNorthWest);
    }

    [TestMethod]
    public void JsonToObject()
    {
      DateTime date = DateTime.Parse("Sep 6 2022");

      WeatherData data = new WeatherData(date);
    }

    [TestMethod]
    public void MassFetch()
    {
      DateTime from = DateTime.Now.AddDays(-10);
      DateTime to = DateTime.Now;

      DataTable dt = WeatherData.MassFetch(from, to);
    }
  }
}
