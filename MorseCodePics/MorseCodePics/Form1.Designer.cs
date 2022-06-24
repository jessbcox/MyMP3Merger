namespace MorseCodePics
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
      this.btnGenerate = new System.Windows.Forms.Button();
      this.txtText = new System.Windows.Forms.TextBox();
      this.lblRes = new System.Windows.Forms.Label();
      this.lblMaxWidth = new System.Windows.Forms.Label();
      this.lblFilePath = new System.Windows.Forms.Label();
      this.nudMaxWidth = new System.Windows.Forms.NumericUpDown();
      this.nudRes = new System.Windows.Forms.NumericUpDown();
      this.btnBrowse = new System.Windows.Forms.Button();
      this.txtFilePath = new System.Windows.Forms.TextBox();
      this.colorDialog1 = new System.Windows.Forms.ColorDialog();
      this.lblForeColor = new System.Windows.Forms.Label();
      this.lblBackColor = new System.Windows.Forms.Label();
      this.pnlForeColor = new System.Windows.Forms.Panel();
      this.pnlBackColor = new System.Windows.Forms.Panel();
      this.chkGradient = new System.Windows.Forms.CheckBox();
      this.lblPreview = new System.Windows.Forms.Label();
      this.panel1 = new System.Windows.Forms.Panel();
      this.pbPreview = new System.Windows.Forms.PictureBox();
      this.chkZoom = new System.Windows.Forms.CheckBox();
      ((System.ComponentModel.ISupportInitialize)(this.nudMaxWidth)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.nudRes)).BeginInit();
      this.panel1.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
      this.SuspendLayout();
      // 
      // btnGenerate
      // 
      this.btnGenerate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.btnGenerate.Location = new System.Drawing.Point(12, 394);
      this.btnGenerate.Name = "btnGenerate";
      this.btnGenerate.Size = new System.Drawing.Size(268, 23);
      this.btnGenerate.TabIndex = 0;
      this.btnGenerate.Text = "Generate";
      this.btnGenerate.UseVisualStyleBackColor = true;
      this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
      // 
      // txtText
      // 
      this.txtText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
      this.txtText.Location = new System.Drawing.Point(12, 202);
      this.txtText.Multiline = true;
      this.txtText.Name = "txtText";
      this.txtText.Size = new System.Drawing.Size(268, 186);
      this.txtText.TabIndex = 1;
      this.txtText.TextChanged += new System.EventHandler(this.GeneratePreview);
      // 
      // lblRes
      // 
      this.lblRes.AutoSize = true;
      this.lblRes.Location = new System.Drawing.Point(9, 9);
      this.lblRes.Name = "lblRes";
      this.lblRes.Size = new System.Drawing.Size(94, 13);
      this.lblRes.TabIndex = 3;
      this.lblRes.Text = "Dot Height/Width:";
      // 
      // lblMaxWidth
      // 
      this.lblMaxWidth.AutoSize = true;
      this.lblMaxWidth.Location = new System.Drawing.Point(12, 48);
      this.lblMaxWidth.Name = "lblMaxWidth";
      this.lblMaxWidth.Size = new System.Drawing.Size(61, 13);
      this.lblMaxWidth.TabIndex = 5;
      this.lblMaxWidth.Text = "Max Width:";
      // 
      // lblFilePath
      // 
      this.lblFilePath.AutoSize = true;
      this.lblFilePath.Location = new System.Drawing.Point(12, 152);
      this.lblFilePath.Name = "lblFilePath";
      this.lblFilePath.Size = new System.Drawing.Size(57, 13);
      this.lblFilePath.TabIndex = 6;
      this.lblFilePath.Text = "File Name:";
      // 
      // nudMaxWidth
      // 
      this.nudMaxWidth.Increment = new decimal(new int[] {
            25,
            0,
            0,
            0});
      this.nudMaxWidth.Location = new System.Drawing.Point(12, 64);
      this.nudMaxWidth.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
      this.nudMaxWidth.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
      this.nudMaxWidth.Name = "nudMaxWidth";
      this.nudMaxWidth.Size = new System.Drawing.Size(268, 20);
      this.nudMaxWidth.TabIndex = 8;
      this.nudMaxWidth.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
      this.nudMaxWidth.ValueChanged += new System.EventHandler(this.GeneratePreview);
      this.nudMaxWidth.Leave += new System.EventHandler(this.GeneratePreview);
      // 
      // nudRes
      // 
      this.nudRes.Location = new System.Drawing.Point(12, 25);
      this.nudRes.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
      this.nudRes.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
      this.nudRes.Name = "nudRes";
      this.nudRes.Size = new System.Drawing.Size(268, 20);
      this.nudRes.TabIndex = 9;
      this.nudRes.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
      this.nudRes.ValueChanged += new System.EventHandler(this.txtRes_ValueChanged);
      // 
      // btnBrowse
      // 
      this.btnBrowse.Location = new System.Drawing.Point(75, 147);
      this.btnBrowse.Name = "btnBrowse";
      this.btnBrowse.Size = new System.Drawing.Size(75, 23);
      this.btnBrowse.TabIndex = 10;
      this.btnBrowse.Text = "Browse...";
      this.btnBrowse.UseVisualStyleBackColor = true;
      this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
      // 
      // txtFilePath
      // 
      this.txtFilePath.Location = new System.Drawing.Point(12, 176);
      this.txtFilePath.Name = "txtFilePath";
      this.txtFilePath.Size = new System.Drawing.Size(268, 20);
      this.txtFilePath.TabIndex = 11;
      // 
      // lblForeColor
      // 
      this.lblForeColor.AutoSize = true;
      this.lblForeColor.Location = new System.Drawing.Point(12, 121);
      this.lblForeColor.Name = "lblForeColor";
      this.lblForeColor.Size = new System.Drawing.Size(64, 13);
      this.lblForeColor.TabIndex = 13;
      this.lblForeColor.Text = "Foreground:";
      // 
      // lblBackColor
      // 
      this.lblBackColor.AutoSize = true;
      this.lblBackColor.Location = new System.Drawing.Point(116, 121);
      this.lblBackColor.Name = "lblBackColor";
      this.lblBackColor.Size = new System.Drawing.Size(68, 13);
      this.lblBackColor.TabIndex = 14;
      this.lblBackColor.Text = "Background:";
      // 
      // pnlForeColor
      // 
      this.pnlForeColor.BackColor = System.Drawing.Color.Black;
      this.pnlForeColor.Location = new System.Drawing.Point(82, 113);
      this.pnlForeColor.Name = "pnlForeColor";
      this.pnlForeColor.Size = new System.Drawing.Size(28, 28);
      this.pnlForeColor.TabIndex = 15;
      this.pnlForeColor.BackColorChanged += new System.EventHandler(this.GeneratePreview);
      this.pnlForeColor.Click += new System.EventHandler(this.pnlForeColor_Click);
      // 
      // pnlBackColor
      // 
      this.pnlBackColor.BackColor = System.Drawing.Color.White;
      this.pnlBackColor.Location = new System.Drawing.Point(190, 113);
      this.pnlBackColor.Name = "pnlBackColor";
      this.pnlBackColor.Size = new System.Drawing.Size(28, 28);
      this.pnlBackColor.TabIndex = 16;
      this.pnlBackColor.BackColorChanged += new System.EventHandler(this.GeneratePreview);
      this.pnlBackColor.Click += new System.EventHandler(this.pnlBackColor_Click);
      // 
      // chkGradient
      // 
      this.chkGradient.AutoSize = true;
      this.chkGradient.Location = new System.Drawing.Point(112, 90);
      this.chkGradient.Name = "chkGradient";
      this.chkGradient.Size = new System.Drawing.Size(88, 17);
      this.chkGradient.TabIndex = 18;
      this.chkGradient.Text = "Use Gradient";
      this.chkGradient.UseVisualStyleBackColor = true;
      this.chkGradient.CheckedChanged += new System.EventHandler(this.GeneratePreview);
      // 
      // lblPreview
      // 
      this.lblPreview.AutoSize = true;
      this.lblPreview.Location = new System.Drawing.Point(3, 6);
      this.lblPreview.Name = "lblPreview";
      this.lblPreview.Size = new System.Drawing.Size(48, 13);
      this.lblPreview.TabIndex = 20;
      this.lblPreview.Text = "Preview:";
      // 
      // panel1
      // 
      this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.panel1.Controls.Add(this.pbPreview);
      this.panel1.Controls.Add(this.lblPreview);
      this.panel1.Location = new System.Drawing.Point(292, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new System.Drawing.Size(292, 429);
      this.panel1.TabIndex = 21;
      // 
      // pbPreview
      // 
      this.pbPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.pbPreview.Location = new System.Drawing.Point(3, 35);
      this.pbPreview.Name = "pbPreview";
      this.pbPreview.Size = new System.Drawing.Size(286, 391);
      this.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
      this.pbPreview.TabIndex = 21;
      this.pbPreview.TabStop = false;
      // 
      // chkZoom
      // 
      this.chkZoom.AutoSize = true;
      this.chkZoom.Checked = true;
      this.chkZoom.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkZoom.Location = new System.Drawing.Point(12, 90);
      this.chkZoom.Name = "chkZoom";
      this.chkZoom.Size = new System.Drawing.Size(94, 17);
      this.chkZoom.TabIndex = 22;
      this.chkZoom.Text = "Zoom Preview";
      this.chkZoom.UseVisualStyleBackColor = true;
      this.chkZoom.CheckedChanged += new System.EventHandler(this.chkZoom_CheckedChanged);
      // 
      // Form1
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(584, 429);
      this.Controls.Add(this.chkZoom);
      this.Controls.Add(this.panel1);
      this.Controls.Add(this.chkGradient);
      this.Controls.Add(this.pnlBackColor);
      this.Controls.Add(this.pnlForeColor);
      this.Controls.Add(this.lblBackColor);
      this.Controls.Add(this.lblForeColor);
      this.Controls.Add(this.txtFilePath);
      this.Controls.Add(this.btnBrowse);
      this.Controls.Add(this.nudRes);
      this.Controls.Add(this.nudMaxWidth);
      this.Controls.Add(this.lblFilePath);
      this.Controls.Add(this.lblMaxWidth);
      this.Controls.Add(this.lblRes);
      this.Controls.Add(this.txtText);
      this.Controls.Add(this.btnGenerate);
      this.Name = "Form1";
      this.Text = "Form1";
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
      ((System.ComponentModel.ISupportInitialize)(this.nudMaxWidth)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.nudRes)).EndInit();
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.Label lblRes;
        private System.Windows.Forms.Label lblMaxWidth;
        private System.Windows.Forms.Label lblFilePath;
        private System.Windows.Forms.NumericUpDown nudMaxWidth;
        private System.Windows.Forms.NumericUpDown nudRes;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Label lblForeColor;
        private System.Windows.Forms.Label lblBackColor;
        private System.Windows.Forms.Panel pnlForeColor;
        private System.Windows.Forms.Panel pnlBackColor;
        private System.Windows.Forms.CheckBox chkGradient;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pbPreview;
    private System.Windows.Forms.CheckBox chkZoom;
  }
}

