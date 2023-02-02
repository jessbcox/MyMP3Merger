using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using WeatherDataLib;
using Xamarin.Forms;

namespace MobileHistoricalWeather
{
  public partial class MainPage : ContentPage
  {
    private DataTable _summary;
    private DataTable _details;

    public MainPage()
    {
      InitializeComponent();

      _summary = WeatherData.GenerateSummaryTable();
      _details = WeatherDetail.GenerateDetailTable();

      DateTime date = DateTime.Now.AddDays(-1);
      dtpDate.Date = date;

      FetchData(date);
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

      WeatherData data = new WeatherData(date);

      SetSummary(data);

      SetDetails(data);
    }

    private void SetDateLabel(DateTime date)
    {
      lblCurDate.Text = $"St. Louis Weather History for {date:MMMM d, yyyy}:";
    }

    private void SetSummary(WeatherData data)
    {
      List<View> highCells = grdSummary.Children.Where(x => Grid.GetRow(x) == 1 && Grid.GetColumn(x) > 0).ToList();
      List<View> lowCells = grdSummary.Children.Where(x => Grid.GetRow(x) == 2 && Grid.GetColumn(x) > 0).ToList();

      data.LoadSummary(_summary);

      SetDataLabelText(_summary.Rows[0], highCells, "High");
      SetDataLabelText(_summary.Rows[1], lowCells, "Low");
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

    private void SetDetails(WeatherData data)
    {
      data.LoadDetails(_details);

      SetNoDetailsLbl(data.Details.Count);
    }

    private void SetNoDetailsLbl(int numDetails)
    {
      if (numDetails > 0)
      {

        lblNoDetails.TextColor = Color.Default;
        lblNoDetails.Text = $"({numDetails} records)";
      }
      else
      {
        lblNoDetails.TextColor = Color.Red;
        lblNoDetails.Text = WeatherData.NoDataMessage;
      }
    }
  }
}
