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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMaxWidth = new System.Windows.Forms.NumericUpDown();
            this.txtRes = new System.Windows.Forms.NumericUpDown();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pnlForeColor = new System.Windows.Forms.Panel();
            this.pnlBackColor = new System.Windows.Forms.Panel();
            this.chkGradient = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaxWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRes)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGenerate
            // 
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
            this.txtText.Location = new System.Drawing.Point(12, 179);
            this.txtText.Multiline = true;
            this.txtText.Name = "txtText";
            this.txtText.Size = new System.Drawing.Size(268, 209);
            this.txtText.TabIndex = 1;
            this.txtText.TextChanged += new System.EventHandler(this.GeneratePreview);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Dot Height/Width:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Max Width:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "File Name:";
            // 
            // txtMaxWidth
            // 
            this.txtMaxWidth.Increment = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.txtMaxWidth.Location = new System.Drawing.Point(12, 64);
            this.txtMaxWidth.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.txtMaxWidth.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.txtMaxWidth.Name = "txtMaxWidth";
            this.txtMaxWidth.Size = new System.Drawing.Size(268, 20);
            this.txtMaxWidth.TabIndex = 8;
            this.txtMaxWidth.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.txtMaxWidth.ValueChanged += new System.EventHandler(this.GeneratePreview);
            this.txtMaxWidth.Leave += new System.EventHandler(this.GeneratePreview);
            // 
            // txtRes
            // 
            this.txtRes.Location = new System.Drawing.Point(12, 25);
            this.txtRes.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.txtRes.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtRes.Name = "txtRes";
            this.txtRes.Size = new System.Drawing.Size(268, 20);
            this.txtRes.TabIndex = 9;
            this.txtRes.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.txtRes.ValueChanged += new System.EventHandler(this.txtRes_ValueChanged);
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(75, 124);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(75, 23);
            this.btnBrowse.TabIndex = 10;
            this.btnBrowse.Text = "Browse...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // txtFilePath
            // 
            this.txtFilePath.Location = new System.Drawing.Point(12, 153);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.Size = new System.Drawing.Size(268, 20);
            this.txtFilePath.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 98);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "Foreground:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(116, 98);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Background:";
            // 
            // pnlForeColor
            // 
            this.pnlForeColor.BackColor = System.Drawing.Color.Black;
            this.pnlForeColor.Location = new System.Drawing.Point(82, 90);
            this.pnlForeColor.Name = "pnlForeColor";
            this.pnlForeColor.Size = new System.Drawing.Size(28, 28);
            this.pnlForeColor.TabIndex = 15;
            this.pnlForeColor.BackColorChanged += new System.EventHandler(this.GeneratePreview);
            this.pnlForeColor.Click += new System.EventHandler(this.pnlForeColor_Click);
            // 
            // pnlBackColor
            // 
            this.pnlBackColor.BackColor = System.Drawing.Color.White;
            this.pnlBackColor.Location = new System.Drawing.Point(190, 90);
            this.pnlBackColor.Name = "pnlBackColor";
            this.pnlBackColor.Size = new System.Drawing.Size(28, 28);
            this.pnlBackColor.TabIndex = 16;
            this.pnlBackColor.BackColorChanged += new System.EventHandler(this.GeneratePreview);
            this.pnlBackColor.Click += new System.EventHandler(this.pnlBackColor_Click);
            // 
            // chkGradient
            // 
            this.chkGradient.AutoSize = true;
            this.chkGradient.Location = new System.Drawing.Point(192, 5);
            this.chkGradient.Name = "chkGradient";
            this.chkGradient.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkGradient.Size = new System.Drawing.Size(88, 17);
            this.chkGradient.TabIndex = 18;
            this.chkGradient.Text = "Use Gradient";
            this.chkGradient.UseVisualStyleBackColor = true;
            this.chkGradient.CheckedChanged += new System.EventHandler(this.GeneratePreview);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(3, 6);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 13);
            this.label6.TabIndex = 20;
            this.label6.Text = "Preview:";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(292, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(292, 429);
            this.panel1.TabIndex = 21;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Location = new System.Drawing.Point(3, 22);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(286, 404);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 429);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.chkGradient);
            this.Controls.Add(this.pnlBackColor);
            this.Controls.Add(this.pnlForeColor);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtFilePath);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtRes);
            this.Controls.Add(this.txtMaxWidth);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtText);
            this.Controls.Add(this.btnGenerate);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.txtMaxWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRes)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown txtMaxWidth;
        private System.Windows.Forms.NumericUpDown txtRes;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel pnlForeColor;
        private System.Windows.Forms.Panel pnlBackColor;
        private System.Windows.Forms.CheckBox chkGradient;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

