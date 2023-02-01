using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Xamarin.Forms;

namespace MobileHistoricalWeather
{
  public partial class MainPage : ContentPage
  {
    private DataTable _summary = new DataTable();
    private DataTable _details = new DataTable();

    public MainPage()
    {
      InitializeComponent();

      lblNoDetails.Text = WeatherData.WeatherData.NoDataMessage;

      CreateSummarySource();
      CreateDetailsSource();

      DateTime date = DateTime.Now.AddDays(-1);
      dtpDate.Date = date;

      FetchData(date);
    }

    private void CreateSummarySource()
    {
      _summary.Columns.Add(" ");
      _summary.Columns.Add("Temperature");
      _summary.Columns.Add("WindSpeed");
      _summary.Columns.Add("Humidity");
      _summary.Columns.Add("Pressure");
      _summary.Columns.Add("Visibility");
    }

    private void CreateDetailsSource()
    {
      _details.Columns.Add("Time");
      _details.Columns.Add("Temp");
      _details.Columns.Add("Weather");
      _details.Columns.Add("Wind Speed");
      _details.Columns.Add("Humidity");
      _details.Columns.Add("Pressure");
      _details.Columns.Add("Visibility");
    }

    private void btnFetchPrevDay_Click(object sender, EventArgs e)
    {
      MoveDay(-1);
    }

    private void btnFetchNextDay_Click(object sender, EventArgs e)
    {
      MoveDay(1);
    }

    private void MoveDay(int numDays)
    {
      DateTime date = dtpDate.Date.AddDays(numDays);
      dtpDate.Date = date;
      FetchData(date);
    }

    private void btnFetch_Click(object sender, EventArgs e)
    {
      FetchData(dtpDate.Date);
    }

    private void FetchData(DateTime date)
    {
      SetDateLabel(date);

      WeatherData.WeatherData data = new WeatherData.WeatherData(date);

      SetSummary(data);

      SetDetails(data);
    }

    private void SetDateLabel(DateTime date)
    {
      lblCurDate.Text = $"St. Louis Weather History for {date:MMMM d, yyyy}:";
    }

    private void SetSummary(WeatherData.WeatherData data)
    {
      List<View> highCells = grdSummary.Children.Where(x => Grid.GetRow(x) == 1 && Grid.GetColumn(x) > 0).ToList();
      List<View> lowCells = grdSummary.Children.Where(x => Grid.GetRow(x) == 2 && Grid.GetColumn(x) > 0).ToList();

      data.LoadSummary(_summary);

      SetDataLabelText(_summary.Rows[0], highCells, "High");
      SetDataLabelText(_summary.Rows[1], lowCells, "Low");
    }

    private void SetDetails(WeatherData.WeatherData data)
    {
      if (!data.Details.Any())
      {
        lblNoDetails.IsVisible = true; 
        grdDetails.IsVisible = false;
      }
      else
      {
        lblNoDetails.IsVisible = false;
        grdDetails.IsVisible = true;
        data.LoadDetails(_details);
      }
    }

    private void SetDataLabelText(DataRow row, List<View> cells, string replaceText)
    {
      foreach (Label cell in cells)
      {
        string id = cell.StyleId.ToString();
        string value = row[id.Replace(replaceText, "")].ToString();
        cell.Text = value;
      }
    }
  }
}
