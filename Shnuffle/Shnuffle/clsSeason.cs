using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

public class clsSeason
{
    int SeasNumber;
    string ShowName, AirYears;
    public ArrayList Episodes = new ArrayList();

    public clsSeason()
    {
        SeasNumber = 0;
        ShowName = "";
        AirYears = "";
    }

    public clsSeason(int s, string show, string a)
    {
        SeasNumber = s;
        ShowName = show;
        AirYears = a;
    }

    #region Set Functions
    public void Set_SeasNumber(int i)
    {
        SeasNumber = i;
    }

    /*public void Set_NumOfEpisodes(int i)
    {
        NumOfEpisodes = i;
    }*/

    public void Set_ShowName(string s)
    {
        ShowName = s;
    }

    public void Set_AirYears(string s)
    {
        AirYears = s;
    }
    #endregion

    #region Get Functions
    public int Get_SeasNumber()
    {
        return SeasNumber;
    }

    public int Get_NumOfEpisodes()
    {
        return Episodes.Count;
    }

    public string Get_ShowName()
    {
        return ShowName;
    }

    public string Get_AirYears()
    {
        return AirYears;
    }
    #endregion

    public bool Deserialize(string line)
    {
        string[] parts;

        parts = line.Split('\t');

        try
        {
            SeasNumber = int.Parse(parts[1]);
            ShowName = parts[2];
            AirYears = parts[3];
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not read info for season: " + parts[2] + " Season " + parts[1] + "\n" + ex.Message);
            return false;
        }
        return true;
    }

    public string Serialize()
    {//code\tseasNum\tshow\tairY
        string line;

        line = "se\t" + SeasNumber.ToString() + "\t" +  ShowName + "\t" + AirYears;

        return line;
    }
}