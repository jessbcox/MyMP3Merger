namespace Randomizer
{
    partial class frmMain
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
            this.nudMax = new System.Windows.Forms.NumericUpDown();
            this.btnGen = new System.Windows.Forms.Button();
            this.btnGenNoDup = new System.Windows.Forms.Button();
            this.btnGenAndSub = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lstNum = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudMax)).BeginInit();
            this.SuspendLayout();
            // 
            // nudMax
            // 
            this.nudMax.Location = new System.Drawing.Point(12, 12);
            this.nudMax.Name = "nudMax";
            this.nudMax.Size = new System.Drawing.Size(77, 20);
            this.nudMax.TabIndex = 0;
            // 
            // btnGen
            // 
            this.btnGen.Location = new System.Drawing.Point(12, 38);
            this.btnGen.Name = "btnGen";
            this.btnGen.Size = new System.Drawing.Size(77, 23);
            this.btnGen.TabIndex = 1;
            this.btnGen.Text = "Generate";
            this.btnGen.UseVisualStyleBackColor = true;
            this.btnGen.Click += new System.EventHandler(this.btnGen_Click);
            // 
            // btnGenNoDup
            // 
            this.btnGenNoDup.Location = new System.Drawing.Point(12, 121);
            this.btnGenNoDup.Name = "btnGenNoDup";
            this.btnGenNoDup.Size = new System.Drawing.Size(77, 48);
            this.btnGenNoDup.TabIndex = 3;
            this.btnGenNoDup.Text = "Generate W/O Duplicates";
            this.btnGenNoDup.UseVisualStyleBackColor = true;
            this.btnGenNoDup.Click += new System.EventHandler(this.btnGenNoDup_Click);
            // 
            // btnGenAndSub
            // 
            this.btnGenAndSub.Location = new System.Drawing.Point(12, 67);
            this.btnGenAndSub.Name = "btnGenAndSub";
            this.btnGenAndSub.Size = new System.Drawing.Size(77, 48);
            this.btnGenAndSub.TabIndex = 2;
            this.btnGenAndSub.Text = "Generate And Subtract One";
            this.btnGenAndSub.UseVisualStyleBackColor = true;
            this.btnGenAndSub.Click += new System.EventHandler(this.btnGenAndSub_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(12, 175);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(77, 23);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lstNum
            // 
            this.lstNum.FormattingEnabled = true;
            this.lstNum.Location = new System.Drawing.Point(95, 12);
            this.lstNum.Name = "lstNum";
            this.lstNum.Size = new System.Drawing.Size(102, 186);
            this.lstNum.TabIndex = 5;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(209, 210);
            this.Controls.Add(this.lstNum);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnGenAndSub);
            this.Controls.Add(this.btnGenNoDup);
            this.Controls.Add(this.btnGen);
            this.Controls.Add(this.nudMax);
            this.Name = "frmMain";
            this.Text = "Randomizer";
            ((System.ComponentModel.ISupportInitialize)(this.nudMax)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudMax;
        private System.Windows.Forms.Button btnGen;
        private System.Windows.Forms.Button btnGenNoDup;
        private System.Windows.Forms.Button btnGenAndSub;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ListBox lstNum;
    }
}

