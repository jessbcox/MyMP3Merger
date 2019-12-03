using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class frmFile : Form
{
    public frmFile()
    {
        InitializeComponent();
    }

    private void btnOK_Click(object sender, EventArgs e)
    {
        if (txtFileName.Text == "")
        {
            MessageBox.Show("Please enter a name for the file in the textbox");
            txtFileName.Focus();
        }
        else
        {
            frmMain.fileName = txtFileName.Text + ".txt";
            Close();
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        frmMain.fileName = "-1";
        Close();
    }
}