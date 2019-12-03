/**
 * Jessica Hoover
 * CNIT 255 Sec 02
 * Lab
 */

using System;
using System.Drawing;
using System.Windows.Forms;

public partial class frmMain : Form
{
    public static void Main()
    {
        frmMain main = new frmMain();
        Application.Run(main);
    }

    public frmMain()
    {
        InitializeComponent();
    }

    private void frmMain_Load(object sender, EventArgs e)
    {
        txtDays1.Text = "0";
        txtDays2.Text = "0";
        txtHours1.Text = "0";
        txtHours2.Text = "0";
        txtMinutes1.Text = "0";
        txtMinutes2.Text = "0";
        txtSeconds1.Text = "0";
        txtSeconds2.Text = "0";
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        int days, hours, mins, secs, div, remainder;

        txtError.Text = "";
        if (ValidateData() == false)
        {
            return;
        }

        days = int.Parse(txtDays1.Text) + int.Parse(txtDays2.Text);
        hours = int.Parse(txtHours1.Text) + int.Parse(txtHours2.Text);
        mins = int.Parse(txtMinutes1.Text) + int.Parse(txtMinutes2.Text);
        secs = int.Parse(txtSeconds1.Text) + int.Parse(txtSeconds2.Text);

        if (secs > 60)
        {
            div = secs / 60;
            remainder = secs % 60;

            mins += div;
            secs = remainder;
        }
        if (mins > 60)
        {
            div = mins / 60;
            remainder = mins % 60;

            hours += div;
            mins = remainder;
        }
        if (hours > 24)
        {
            div = hours / 24;
            remainder = hours % 24;

            days += div;
            hours = remainder;
        }

        txtAnsDays.Text = days.ToString();
        txtAnsHours.Text = hours.ToString();
        txtAnsMinutes.Text = mins.ToString();
        txtAnsSeconds.Text = secs.ToString();
    }

    private void btnSubtract_Click(object sender, EventArgs e)
    {
        int d1, d2, h1, h2, m1, m2, s1, s2;
        int days, hours, mins, secs;

        txtError.Text = "";
        if (ValidateData() == false)
        {
            return;
        }

        d1 = int.Parse(txtDays1.Text);
        d2 = int.Parse(txtDays2.Text);
        h1 = int.Parse(txtHours1.Text);
        h2 = int.Parse(txtHours2.Text);
        m1 = int.Parse(txtMinutes1.Text);
        m2 = int.Parse(txtMinutes2.Text);
        s1 = int.Parse(txtSeconds1.Text);
        s2 = int.Parse(txtSeconds2.Text);

        if (s1 < s2)    //seconds
        {
            if (m1 == 0 && h1 == 0 && d1 == 0)
            {
                txtError.Text = "Cannot perform this operation";
                return;
            }
            if (m1 == 0 && h1 == 0)
            {
                d1--;
                h1 += 24;
            }
            if (m1 == 0)
            {
                h1--;
                m1 += 60;
            }
            
            m1--;
            s1 += 60;
        
        }
        if (m1 < m2)    //minutes
        {
            if (h1 == 0 && d1 == 0)
            {
                txtError.Text = "Cannot perform this operation";
                return;
            }
            if (h1 == 0)
            {
                d1--;
                h1 += 60;
            }

            h1--;
            m1 += 60;

        }
        if (h1 < h2)
        {
            if (d1 == 0)
            {
                txtError.Text = "Cannot perform this operation";
                return;
            }
            
            d1--;
            h1 += 24;
        }

        days = d1 - d2;
        hours = h1 - h2;
        mins = m1 - m2;
        secs = s1 - s2;

        txtAnsDays.Text = days.ToString();
        txtAnsHours.Text = hours.ToString();
        txtAnsMinutes.Text = mins.ToString();
        txtAnsSeconds.Text = secs.ToString();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearTexts();
        txtAnsDays.Text = "";
        txtAnsHours.Text = "";
        txtAnsMinutes.Text = "";
        txtAnsSeconds.Text = "";
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void ClearTexts()
    {
        txtDays1.Text = "0";
        txtDays2.Text = "0";
        txtHours1.Text = "0";
        txtHours2.Text = "0";
        txtMinutes1.Text = "0";
        txtMinutes2.Text = "0";
        txtSeconds1.Text = "0";
        txtSeconds2.Text = "0";
        txtError.Text = "";
    }

    private bool ValidateData()
    {
        int i;

        if (int.TryParse(txtDays1.Text, out i) == false)
        {
            txtError.Text = "Enter a valid integer";
            txtDays1.Focus();
            return false;
        }
        if (int.TryParse(txtHours1.Text, out i) == false)
        {
            txtError.Text = "Enter a valid integer";
            txtHours1.Focus();
            return false;
        }
        if (int.TryParse(txtMinutes1.Text, out i) == false)
        {
            txtError.Text = "Enter a valid integer";
            txtMinutes1.Focus();
            return false;
        }
        if (int.TryParse(txtSeconds1.Text, out i) == false)
        {
            txtError.Text = "Enter a valid integer";
            txtSeconds1.Focus();
            return false;
        }
        if (int.TryParse(txtDays2.Text, out i) == false)
        {
            txtError.Text = "Enter a valid integer";
            txtDays2.Focus();
            return false;
        }
        if (int.TryParse(txtHours2.Text, out i) == false)
        {
            txtError.Text = "Enter a valid integer";
            txtHours2.Focus();
            return false;
        }
        if (int.TryParse(txtMinutes2.Text, out i) == false)
        {
            txtError.Text = "Enter a valid integer";
            txtMinutes2.Focus();
            return false;
        }
        if (int.TryParse(txtSeconds2.Text, out i) == false)
        {
            txtError.Text = "Enter a valid integer";
            txtSeconds2.Focus();
            return false;
        }

        return true;
    }
}