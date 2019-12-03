using System;
using System.Drawing;
using System.Windows.Forms;

public partial class frmNewCharacter : Form
{
    int Season, Episode;

    public frmNewCharacter()
    {
        InitializeComponent();
    }

    public frmNewCharacter(int se, int ep)
    {
        InitializeComponent();
        Season = se;
        Episode = ep;
    }

    private void btnAdd6_Click(object sender, EventArgs e)
    {
        if (txtName.Text == "")
        {
            MessageBox.Show("Please enter a character name", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtName.Focus();
            return;
        }

        ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Characters.Add(txtName.Text);

        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        Close();
    }
}