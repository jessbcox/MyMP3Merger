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

      SetGridBackgrounds();

      _summary = WeatherData.GenerateSummaryTable();
      _details = WeatherDetail.GenerateDetailTable();

      DateTime date = DateTime.Now.AddDays(-1);
      dtpDate.Date = date;

      SetDetailColumnDefinitions();

      FetchData(date);
    }

    private void SetGridBackgrounds()
    {
      if (Application.Current.RequestedTheme == OSAppTheme.Light)
      {
        grdSummary.BackgroundColor = Color.LightGray;
        grdDetailHdrs.BackgroundColor = Color.LightGray;
        grdDetails.BackgroundColor = Color.LightGray;
      }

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

    private void dtpDate_ValueChanged(object sender, DateChangedEventArgs e)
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

    private void SetDetailColumnDefinitions()
    {
      ColumnDefinition timeDef = new ColumnDefinition { Width = new GridLength(1.5, GridUnitType.Star) };
      grdDetailHdrs.ColumnDefinitions.Add(timeDef);
      grdDetails.ColumnDefinitions.Add(timeDef);

      ColumnDefinition tempDef = new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) };
      grdDetailHdrs.ColumnDefinitions.Add(tempDef);
      grdDetails.ColumnDefinitions.Add(tempDef);

      ColumnDefinition weatherDef = new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) };
      grdDetailHdrs.ColumnDefinitions.Add(weatherDef);
      grdDetails.ColumnDefinitions.Add(weatherDef);

      ColumnDefinition windDef = new ColumnDefinition { Width = new GridLength(1.5, GridUnitType.Star) };
      grdDetailHdrs.ColumnDefinitions.Add(windDef);
      grdDetails.ColumnDefinitions.Add(windDef);

      ColumnDefinition humidityDef = new ColumnDefinition { Width = new GridLength(1.5, GridUnitType.Star) };
      grdDetailHdrs.ColumnDefinitions.Add(humidityDef);
      grdDetails.ColumnDefinitions.Add(humidityDef);

      ColumnDefinition pressureDef = new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) };
      grdDetailHdrs.ColumnDefinitions.Add(pressureDef);
      grdDetails.ColumnDefinitions.Add(pressureDef);

      ColumnDefinition visibilityDef = new ColumnDefinition { Width = new GridLength(1.5, GridUnitType.Star) };
      grdDetailHdrs.ColumnDefinitions.Add(visibilityDef);
      grdDetails.ColumnDefinitions.Add(visibilityDef);
    }

    private void CreateDetailGridRow(DataRow row, int rowNum)
    {
      int col = 0;
      foreach (string item in row.ItemArray)
        CreateDetailLabel(item, col++, rowNum);
    }

    private void CreateDetailLabel(string text, int colNum, int rowNum)
    {
      Label label = new Label
      {
        Text = text
      };

      label.FontSize = Device.GetNamedSize(NamedSize.Micro, label);

      grdDetails.Children.Add(label, colNum, rowNum);
    }

    private void SetDetails(WeatherData data)
    {
      data.LoadDetails(_details);

      SetNoDetailsLbl(data.Details.Count);

      DisplayDetails();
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

    private void DisplayDetails()
    {
      grdDetails.Children.Clear();

      int rowNum = 0;
      foreach (DataRow row in _details.Rows)
        CreateDetailGridRow(row, rowNum++);
    }
  }
}
