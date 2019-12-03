using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

public class clsShow
{
    string ShowName;
    public ArrayList Seasons = new ArrayList();

    public clsShow()
    {
        ShowName = "";
    }

    public clsShow(string s)
    {
        ShowName = s;
    }

    #region Set Functions
    /*public void Set_NumOfSeasons(int i)
    {
        NumOfSeasons = i;
    }*/

    public void Set_ShowName(string s)
    {
        ShowName = s;
    }
    #endregion

    #region Get Functions
    public int Get_NumOfEpisodes()
    {
        int num = 0;

        foreach (clsSeason s in Seasons)
        {
            num = num + s.Get_NumOfEpisodes();
        }

        return num;
    }
    public int Get_NumOfSeasons()
    {
        return Seasons.Count;
    }

    public string Get_ShowName()
    {
        return ShowName;
    }
    #endregion

    public bool Deserialize(string line)
    {
        string[] parts;

        parts = line.Split('\t');

        try
        {
            ShowName = parts[1];
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not read info for show: " + parts[1] + "\n" + ex.Message);
            return false;
        }
        return true;
    }

    public string Serialize()
    {//code\tshow
        string line;

        line = "sh\t" + ShowName;

        return line;
    }
}