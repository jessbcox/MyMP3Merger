using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Extensions.Generic;

namespace MorseCodePics
{
    public partial class Form1 : Form
    {
        private Bitmap BmpDot;
        private Bitmap BmpSpace;
        private Bitmap BmpFinal;

        public Form1()
        {
            InitializeComponent();
            AlphabetDictionary.Initialize();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!txtFilePath.Text.HasValue())
            {
                MessageBox.Show("Please enter a file name.", "File name is missing", MessageBoxButtons.OK);
                return;
            }

            BmpFinal.Save(txtFilePath.Text);

            MessageBox.Show("Success!", "", MessageBoxButtons.OK);

        }

        //private void btnGenerate_Click(object sender, EventArgs e)
        //{
        //    #region Validation

        //    if (!txtRes.Text.HasValue())
        //    {
        //        MessageBox.Show("Please enter the height and width for a dot.", "Resolution is missing", MessageBoxButtons.OK);
        //        return;
        //    }

        //    if (!txtMaxWidth.Text.HasValue())
        //    {
        //        MessageBox.Show("Please enter the max width.", "Max width is missing", MessageBoxButtons.OK);
        //        return;
        //    }

        //    if (!txtFilePath.Text.HasValue())
        //    {
        //        MessageBox.Show("Please enter a file name.", "File name is missing", MessageBoxButtons.OK);
        //        return;
        //    }

        //    if (!txtText.Text.HasValue())
        //    {
        //        MessageBox.Show("Please enter some text.", "Text is missing", MessageBoxButtons.OK);
        //        return;
        //    }

        //    #endregion End - Validation

        //    string text = txtText.Text.ToUpper();
        //    List<bool> morse = text.ToMorse(false).ToList();

        //    int maxWidth = int.Parse(txtMaxWidth.Text);
        //    int bmpSize = (int)txtRes.Value;

        //    if (chkGradient.Checked)
        //    {
        //        BmpDot = new Bitmap(1, 1);
        //        BmpSpace = new Bitmap(1, 1);

        //        BmpDot.SetPixel(0, 0, pnlForeColor.BackColor);
        //        BmpSpace.SetPixel(0, 0, pnlBackColor.BackColor);
                
        //        BmpDot = new Bitmap(BmpDot, new Size(bmpSize, bmpSize));
        //        BmpSpace = new Bitmap(BmpSpace, new Size(bmpSize, bmpSize));
        //    }
        //    else
        //    {
        //        BmpDot = new Bitmap(bmpSize, bmpSize);
        //        BmpSpace = new Bitmap(bmpSize, bmpSize);

        //        Graphics g = Graphics.FromImage(BmpDot);
        //        g.Clear(pnlForeColor.BackColor);

        //        g = Graphics.FromImage(BmpSpace);
        //        g.Clear(pnlBackColor.BackColor);
        //    }

        //    int totalWidth;
        //    int totalHeight;

        //    if (morse.Count*BmpDot.Width > maxWidth)
        //    {
        //        totalWidth = maxWidth;
        //        totalHeight = (((morse.Count*BmpDot.Width)/maxWidth) + 1)*BmpDot.Height;
        //    }
        //    else
        //    {
        //        totalWidth = morse.Count*BmpDot.Width;
        //        totalHeight = BmpDot.Height;
        //    }

        //    using (Bitmap bmpFinal = new Bitmap(totalWidth, totalHeight))
        //    using (Graphics g = Graphics.FromImage(bmpFinal))
        //    {
        //        g.DrawImage(morse[0] ? BmpDot : BmpSpace, new Point(0, 0));
        //        int currentX = bmpSize;
        //        int currentY = 0;
        //        morse.RemoveAt(0);

        //        foreach (bool b in morse)
        //        {
        //            if (currentX + bmpSize > maxWidth)
        //            {
        //                currentX = 0;
        //                currentY += bmpSize;
        //            }

        //            Image currentImage = b ? BmpDot : BmpSpace;
        //            Point currentPoint = new Point(currentX, currentY);
        //            g.DrawImage(currentImage, currentPoint);
        //            currentX += bmpSize;
        //        }
                    
        //        bmpFinal.Save(txtFilePath.Text);

        //        MessageBox.Show("Success!", "", MessageBoxButtons.OK);
        //    }

        //    BmpDot.Dispose();
        //    BmpSpace.Dispose();
        //}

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
            if (!txtRes.Text.HasValue() || !txtMaxWidth.Text.HasValue() || !txtText.Text.HasValue())
            {
                pictureBox1.Image = null;
                return;
            }

            string text = txtText.Text.ToUpper();
            List<bool> morse = text.ToMorse(false).ToList();

            int maxWidth = int.Parse(txtMaxWidth.Text);
            int bmpSize = (int)txtRes.Value;

            if (chkGradient.Checked)
            {
                BmpDot = new Bitmap(1, 1);
                BmpSpace = new Bitmap(1, 1);

                BmpDot.SetPixel(0, 0, pnlForeColor.BackColor);
                BmpSpace.SetPixel(0, 0, pnlBackColor.BackColor);

                BmpDot = new Bitmap(BmpDot, new Size(bmpSize, bmpSize));
                BmpSpace = new Bitmap(BmpSpace, new Size(bmpSize, bmpSize));
            }
            else
            {
                BmpDot = new Bitmap(bmpSize, bmpSize);
                BmpSpace = new Bitmap(bmpSize, bmpSize);

                Graphics g = Graphics.FromImage(BmpDot);
                g.Clear(pnlForeColor.BackColor);

                g = Graphics.FromImage(BmpSpace);
                g.Clear(pnlBackColor.BackColor);
            }

            int totalWidth;
            int totalHeight;

            if (morse.Count * BmpDot.Width > maxWidth)
            {
                totalWidth = maxWidth;
                totalHeight = (((morse.Count * BmpDot.Width) / maxWidth) + 1) * BmpDot.Height;
            }
            else
            {
                totalWidth = morse.Count * BmpDot.Width;
                totalHeight = BmpDot.Height;
            }

            BmpFinal = new Bitmap(totalWidth, totalHeight);
            using (Graphics g = Graphics.FromImage(BmpFinal))
            {
                g.DrawImage(morse[0] ? BmpDot : BmpSpace, new Point(0, 0));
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

                    Image currentImage = b ? BmpDot : BmpSpace;
                    Point currentPoint = new Point(currentX, currentY);
                    g.DrawImage(currentImage, currentPoint);
                    currentX += bmpSize;
                }

                pictureBox1.Image = BmpFinal;
                //pictureBox1.Image.SetPropertyItem(new PropertyItem());//Size = AutoScaleBaseSize
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            BmpDot?.Dispose();
            BmpSpace?.Dispose();
            BmpFinal?.Dispose();
        }

        private void txtRes_ValueChanged(object sender, EventArgs e)
        {
            txtMaxWidth.Increment = (int)((NumericUpDown) sender).Value;

            if (txtMaxWidth.Text.HasValue() && txtRes.Text.HasValue())
            {
                decimal remainder = txtMaxWidth.Value%txtRes.Value;

                if (remainder != 0)
                {
                    if (remainder > txtRes.Value%2)
                        txtMaxWidth.Value -= remainder;
                    else
                        txtMaxWidth.Value += remainder;
                }

                bool even = txtMaxWidth.Value%txtRes.Value == 0;
            }

            GeneratePreview(sender, e);
        }
    }
}
