using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Extensions.Generic;

namespace MorseCodePics
{
    public partial class Form1 : Form
    {
        private Bitmap _bmpDot;
        private Bitmap _bmpSpace;
        private Bitmap _bmpFinal;
        private int _previewOffset;
    
        public Form1()
        {
            InitializeComponent();
            AlphabetDictionary.Initialize();
            _previewOffset = pbPreview.Top;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!txtFilePath.Text.HasValue())
            {
                MessageBox.Show("Please enter a file name.", "File name is missing", MessageBoxButtons.OK);
                return;
            }

            if (_bmpFinal == null)
            {
                MessageBox.Show("There is nothing to save.", "Data is missing", MessageBoxButtons.OK);
                return;
            }

            _bmpFinal.Save(txtFilePath.Text);

            MessageBox.Show("Success!", "", MessageBoxButtons.OK);
        }
    
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            SaveFileDialog sd = new SaveFileDialog
            {
                DefaultExt = ".bmp",
                Filter = "Bitmap|*.bmp|JPEG|*.jpg"
            };

            if (txtFilePath.Text.HasValue())
                sd.InitialDirectory = new FileInfo(txtFilePath.Text).DirectoryName;

            sd.ShowDialog();

            if (sd.FileName.HasValue())
                txtFilePath.Text = sd.FileName;
        }
        
        private void pnlForeColor_Click(object sender, EventArgs e)
        {
            DialogResult dr = colorDialog1.ShowDialog();

            if (dr == DialogResult.OK)
                pnlForeColor.BackColor = colorDialog1.Color;
        }

        private void pnlBackColor_Click(object sender, EventArgs e)
        {
            DialogResult dr = colorDialog1.ShowDialog();

            if (dr == DialogResult.OK)
                pnlBackColor.BackColor = colorDialog1.Color;
        }
        
        private void GeneratePreview(object sender, EventArgs e)
        {
            if (!nudRes.Text.HasValue() || !nudMaxWidth.Text.HasValue() || !txtText.Text.HasValue())
            {
                lblPreview.Text = "Preview:";
                pbPreview.Image = null;
                return;
            }

            string text = txtText.Text.ToUpper();
            List<bool> morse = text.ToMorse(false).ToList();

            int maxWidth = (int)nudMaxWidth.Value;
            int bmpSize = (int)nudRes.Value;

            List<int> factors = FindFactors(morse.Count);
            List<string> recommendations = new List<string>();

            factors.ForEach(x => recommendations.Add((x * bmpSize).ToString()));

            lblPreview.Text = $"Preview: ({morse.Count} dot{(morse.Count > 1 ? "s" : string.Empty)}){Environment.NewLine}" +
                              $"Recommended Widths: {(recommendations.Any() ? recommendations.Aggregate((c, n) => $"{c}, {n}") : "None")}";

            if (chkGradient.Checked)
            {
                //Start with a size of 1 pixel and resize in order to get the correct size of dot
                _bmpDot = new Bitmap(1, 1);
                _bmpSpace = new Bitmap(1, 1);
                
                _bmpDot.SetPixel(0, 0, pnlForeColor.BackColor);
                _bmpSpace.SetPixel(0, 0, pnlBackColor.BackColor);

                _bmpDot = new Bitmap(_bmpDot, new Size(bmpSize, bmpSize));
                _bmpSpace = new Bitmap(_bmpSpace, new Size(bmpSize, bmpSize));
            }
            else
            {
                _bmpDot = new Bitmap(bmpSize, bmpSize);
                _bmpSpace = new Bitmap(bmpSize, bmpSize);

                Graphics g = Graphics.FromImage(_bmpDot);
                g.Clear(pnlForeColor.BackColor);

                g = Graphics.FromImage(_bmpSpace);
                g.Clear(pnlBackColor.BackColor);
            }

            int totalWidth;
            int totalHeight;

            if (morse.Count * _bmpDot.Width > maxWidth)
            {
                totalWidth = maxWidth;
                totalHeight = (((morse.Count * _bmpDot.Width) / maxWidth) + 1) * _bmpDot.Height;
            }
            else
            {
                totalWidth = morse.Count * _bmpDot.Width;
                totalHeight = _bmpDot.Height;
            }

            _bmpFinal = new Bitmap(totalWidth, totalHeight);
            using (Graphics g = Graphics.FromImage(_bmpFinal))
            {
                g.DrawImage(morse[0] ? _bmpDot : _bmpSpace, new Point(0, 0));
                int currentX = bmpSize;
                int currentY = 0;
                morse.RemoveAt(0);

                foreach (bool b in morse)
                {
                    if (currentX + bmpSize > maxWidth)
                    {
                        currentX = 0;
                        currentY += bmpSize;
                    }
                    
                    g.DrawImage(b ? _bmpDot : _bmpSpace, new Point(currentX, currentY));
                    currentX += bmpSize;
                }

                if (morse.Count * bmpSize > maxWidth)
                    while (currentX + bmpSize <= maxWidth)
                    {
                        g.DrawImage(_bmpSpace, new Point(currentX, currentY));
                        currentX += bmpSize;
                    }

                pbPreview.Image = _bmpFinal;
                pbPreview.Refresh();
            }
        }
    
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _bmpDot?.Dispose();
            _bmpSpace?.Dispose();
            _bmpFinal?.Dispose();
        }

        private void txtRes_ValueChanged(object sender, EventArgs e)
        {
            nudMaxWidth.Increment = (int)((NumericUpDown) sender).Value;

            if (nudMaxWidth.Text.HasValue() && nudRes.Text.HasValue())
            {
                decimal remainder = nudMaxWidth.Value % nudRes.Value;

                if (remainder != 0)
                {
                    if (remainder >= nudRes.Value / 2)
                        nudMaxWidth.Value += remainder;
                    else
                        nudMaxWidth.Value -= remainder;
                }
            }

            GeneratePreview(sender, e);
        }

        private List<int> FindFactors(int count)
        {
          List<int> factors = new List<int>();

          for (int i = 2; i <= count / 2; i++)
              if (count % i == 0)
                factors.Add(i);
          
          return factors;
        }

        private void chkZoom_CheckedChanged(object sender, EventArgs e)
        {
            if (chkZoom.Checked)
            {
                pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
                pbPreview.Size = new Size(panel1.Width - pbPreview.Margin.Left - pbPreview.Margin.Right, panel1.Height - _previewOffset - pbPreview.Margin.Top);
            }
            else
                pbPreview.SizeMode = PictureBoxSizeMode.AutoSize;
            
            pbPreview.Refresh();
        }
    }
}
