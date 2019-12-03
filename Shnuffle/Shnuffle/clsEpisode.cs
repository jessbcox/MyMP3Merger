using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

public class clsEpisode
{
    int Season, EpNumber;
    string EpName, Synopsis, ShowName;
    DateTime AirDate;
    public ArrayList Characters = new ArrayList();

    public clsEpisode()
    {
        Season = 0;
        EpNumber = 0;
        EpName = "";
        Synopsis = "None";
        ShowName = "";
        AirDate = DateTime.Now;
    }

    public clsEpisode(int seas, int epNum, string nam, string syn, string show, DateTime a)
    {
        Season = seas;
        EpNumber = epNum;
        EpName = nam;
        Synopsis = syn;
        ShowName = show;
        AirDate = a;
    }

    #region Set Functions
    public void Set_Season(int s)
    {
        Season = s;
    }

    public void Set_EpNumber(int e)
    {
        EpNumber = e;
    }

    public void Set_EpName(string s)
    {
        EpName = s;
    }

    public void Set_Synopsis(string s)
    {
        Synopsis = s;
    }

    public void Set_ShowName(string s)
    {
        ShowName = s;
    }

    public void Set_AirDate(DateTime d)
    {
        AirDate = d;
    }
    #endregion

    #region Get Functions
    public int Get_Season()
    {
        return Season;
    }

    public int Get_EpNumber()
    {
        return EpNumber;
    }

    public string Get_EpName()
    {
        return EpName;
    }

    public string Get_Synopsis()
    {
        return Synopsis;
    }

    public string Get_ShowName()
    {
        return ShowName;
    }

    public DateTime Get_AirDate()
    {
        return AirDate;
    }
    #endregion

    public bool Deserialize(string line)
    {
        int i;
        string[] parts;

        parts = line.Split('\t');

        try
        {
            Season = int.Parse(parts[1]);
            EpNumber = int.Parse(parts[2]);
            EpName = parts[3];
            Synopsis = parts[4];
            ShowName = parts[5];
            AirDate = DateTime.Parse(parts[6]);

            for (i = 7; i < parts.Length; i++)
            {
                Characters.Add(parts[i]);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not read info for episode: " + parts[5] + " Season " + parts[1] + " Episode " + parts[2] + "\n" + ex.Message);
            return false;
        }
        return true;
    }

    public string Serialize()
    {//code	season	epNum	epName	syn	show	date	characters
        string line;

        line = "ep\t" + Season.ToString() + "\t" + EpNumber.ToString() + "\t" + EpName + "\t" + Synopsis + "\t"+ ShowName + "\t" + AirDate.ToShortDateString();

        foreach (string s in Characters)
        {
            line = line + "\t" + s;
        }

        return line;
    }

}