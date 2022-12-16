using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HistoricalWeather
{
  public class WeatherData
  {
    public DateTime Date { get; set; }
    
  }

  public class WeatherDetail
  {
    public DateTime Time { get; }
    public double Temperature { get; }
    public string Description { get; }
    public int WindSpeed { get; }
    public double WindDegrees { get; }
    public Direction WindDirection => CardinalDirection.GetDirection(WindDegrees);
    public int Humidity { get; }
    public double Barometer { get; }
    public int Visibility { get; }
  }
}
