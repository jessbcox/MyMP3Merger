namespace MyTV
{
    partial class MyTV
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
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlCreate = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMax = new System.Windows.Forms.TextBox();
            this.chkRandom = new System.Windows.Forms.CheckBox();
            this.lblSaved = new System.Windows.Forms.Label();
            this.btnSpecial = new System.Windows.Forms.Button();
            this.btnMiniSeries = new System.Windows.Forms.Button();
            this.btnFullHour = new System.Windows.Forms.Button();
            this.btnHour = new System.Windows.Forms.Button();
            this.btnSitcom = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblSessionName = new System.Windows.Forms.Label();
            this.btnBack1 = new System.Windows.Forms.Button();
            this.chkLstShows = new System.Windows.Forms.CheckedListBox();
            this.grpPlayOrder = new System.Windows.Forms.GroupBox();
            this.radRandom = new System.Windows.Forms.RadioButton();
            this.radRepeating = new System.Windows.Forms.RadioButton();
            this.pnlLoad = new System.Windows.Forms.Panel();
            this.txtPlayOrder = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMax2 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lstShows = new System.Windows.Forms.ListBox();
            this.lstSessions = new System.Windows.Forms.ListBox();
            this.btnLoad2 = new System.Windows.Forms.Button();
            this.btnBack2 = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.pnlCreate.SuspendLayout();
            this.grpPlayOrder.SuspendLayout();
            this.pnlLoad.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreate.Location = new System.Drawing.Point(77, 117);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(142, 42);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Text = "Create Session";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.Location = new System.Drawing.Point(77, 163);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(142, 42);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "Load Session";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.btnLoad);
            this.pnlMain.Controls.Add(this.btnCreate);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(292, 324);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlCreate
            // 
            this.pnlCreate.Controls.Add(this.label1);
            this.pnlCreate.Controls.Add(this.txtMax);
            this.pnlCreate.Controls.Add(this.chkRandom);
            this.pnlCreate.Controls.Add(this.lblSaved);
            this.pnlCreate.Controls.Add(this.btnSpecial);
            this.pnlCreate.Controls.Add(this.btnMiniSeries);
            this.pnlCreate.Controls.Add(this.btnFullHour);
            this.pnlCreate.Controls.Add(this.btnHour);
            this.pnlCreate.Controls.Add(this.btnSitcom);
            this.pnlCreate.Controls.Add(this.btnPlay);
            this.pnlCreate.Controls.Add(this.btnSave);
            this.pnlCreate.Controls.Add(this.txtName);
            this.pnlCreate.Controls.Add(this.lblSessionName);
            this.pnlCreate.Controls.Add(this.btnBack1);
            this.pnlCreate.Controls.Add(this.chkLstShows);
            this.pnlCreate.Controls.Add(this.grpPlayOrder);
            this.pnlCreate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCreate.Location = new System.Drawing.Point(0, 0);
            this.pnlCreate.Name = "pnlCreate";
            this.pnlCreate.Size = new System.Drawing.Size(292, 324);
            this.pnlCreate.TabIndex = 2;
            this.pnlCreate.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 106);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 13);
            this.label1.TabIndex = 19;
            this.label1.Text = "Max Number of Shows in Loop:";
            // 
            // txtMax
            // 
            this.txtMax.Location = new System.Drawing.Point(164, 103);
            this.txtMax.MaxLength = 2;
            this.txtMax.Name = "txtMax";
            this.txtMax.Size = new System.Drawing.Size(20, 20);
            this.txtMax.TabIndex = 18;
            // 
            // chkRandom
            // 
            this.chkRandom.AutoSize = true;
            this.chkRandom.Location = new System.Drawing.Point(12, 80);
            this.chkRandom.Name = "chkRandom";
            this.chkRandom.Size = new System.Drawing.Size(109, 17);
            this.chkRandom.TabIndex = 17;
            this.chkRandom.Text = "Begin at random?";
            this.chkRandom.UseVisualStyleBackColor = true;
            this.chkRandom.CheckedChanged += new System.EventHandler(this.HideSaveLabel);
            this.chkRandom.Click += new System.EventHandler(this.HideSaveLabel);
            // 
            // lblSaved
            // 
            this.lblSaved.AutoSize = true;
            this.lblSaved.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaved.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblSaved.Location = new System.Drawing.Point(172, 56);
            this.lblSaved.Name = "lblSaved";
            this.lblSaved.Size = new System.Drawing.Size(74, 24);
            this.lblSaved.TabIndex = 16;
            this.lblSaved.Text = "Saved!";
            this.lblSaved.Visible = false;
            // 
            // btnSpecial
            // 
            this.btnSpecial.Location = new System.Drawing.Point(205, 260);
            this.btnSpecial.Name = "btnSpecial";
            this.btnSpecial.Size = new System.Drawing.Size(75, 23);
            this.btnSpecial.TabIndex = 15;
            this.btnSpecial.Text = "Special";
            this.btnSpecial.UseVisualStyleBackColor = true;
            this.btnSpecial.Click += new System.EventHandler(this.btnSpecial_Click);
            // 
            // btnMiniSeries
            // 
            this.btnMiniSeries.Location = new System.Drawing.Point(205, 229);
            this.btnMiniSeries.Name = "btnMiniSeries";
            this.btnMiniSeries.Size = new System.Drawing.Size(75, 23);
            this.btnMiniSeries.TabIndex = 14;
            this.btnMiniSeries.Text = "Mini Series";
            this.btnMiniSeries.UseVisualStyleBackColor = true;
            this.btnMiniSeries.Click += new System.EventHandler(this.btnMiniSeries_Click);
            // 
            // btnFullHour
            // 
            this.btnFullHour.Location = new System.Drawing.Point(205, 198);
            this.btnFullHour.Name = "btnFullHour";
            this.btnFullHour.Size = new System.Drawing.Size(75, 23);
            this.btnFullHour.TabIndex = 13;
            this.btnFullHour.Text = "Full Hour";
            this.btnFullHour.UseVisualStyleBackColor = true;
            this.btnFullHour.Click += new System.EventHandler(this.btnFullHour_Click);
            // 
            // btnHour
            // 
            this.btnHour.Location = new System.Drawing.Point(205, 167);
            this.btnHour.Name = "btnHour";
            this.btnHour.Size = new System.Drawing.Size(75, 23);
            this.btnHour.TabIndex = 12;
            this.btnHour.Text = "Hour";
            this.btnHour.UseVisualStyleBackColor = true;
            this.btnHour.Click += new System.EventHandler(this.btnHour_Click);
            // 
            // btnSitcom
            // 
            this.btnSitcom.Location = new System.Drawing.Point(205, 136);
            this.btnSitcom.Name = "btnSitcom";
            this.btnSitcom.Size = new System.Drawing.Size(75, 23);
            this.btnSitcom.TabIndex = 11;
            this.btnSitcom.Text = "Sitcom";
            this.btnSitcom.UseVisualStyleBackColor = true;
            this.btnSitcom.Click += new System.EventHandler(this.btnSitcom_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.Location = new System.Drawing.Point(196, 289);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(84, 23);
            this.btnPlay.TabIndex = 10;
            this.btnPlay.Text = "Save and Play";
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(104, 289);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(84, 23);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(148, 12);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(132, 20);
            this.txtName.TabIndex = 8;
            this.txtName.TextChanged += new System.EventHandler(this.HideSaveLabel);
            // 
            // lblSessionName
            // 
            this.lblSessionName.AutoSize = true;
            this.lblSessionName.Location = new System.Drawing.Point(104, 15);
            this.lblSessionName.Name = "lblSessionName";
            this.lblSessionName.Size = new System.Drawing.Size(38, 13);
            this.lblSessionName.TabIndex = 7;
            this.lblSessionName.Text = "Name:";
            // 
            // btnBack1
            // 
            this.btnBack1.Location = new System.Drawing.Point(12, 289);
            this.btnBack1.Name = "btnBack1";
            this.btnBack1.Size = new System.Drawing.Size(84, 23);
            this.btnBack1.TabIndex = 6;
            this.btnBack1.Text = "Back";
            this.btnBack1.UseVisualStyleBackColor = true;
            this.btnBack1.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // chkLstShows
            // 
            this.chkLstShows.FormattingEnabled = true;
            this.chkLstShows.Location = new System.Drawing.Point(12, 129);
            this.chkLstShows.Name = "chkLstShows";
            this.chkLstShows.Size = new System.Drawing.Size(187, 154);
            this.chkLstShows.TabIndex = 5;
            this.chkLstShows.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.HideSaveLabel);
            // 
            // grpPlayOrder
            // 
            this.grpPlayOrder.Controls.Add(this.radRandom);
            this.grpPlayOrder.Controls.Add(this.radRepeating);
            this.grpPlayOrder.Location = new System.Drawing.Point(12, 9);
            this.grpPlayOrder.Name = "grpPlayOrder";
            this.grpPlayOrder.Size = new System.Drawing.Size(86, 65);
            this.grpPlayOrder.TabIndex = 4;
            this.grpPlayOrder.TabStop = false;
            this.grpPlayOrder.Text = "Play Order";
            // 
            // radRandom
            // 
            this.radRandom.AutoSize = true;
            this.radRandom.Checked = true;
            this.radRandom.Location = new System.Drawing.Point(6, 19);
            this.radRandom.Name = "radRandom";
            this.radRandom.Size = new System.Drawing.Size(65, 17);
            this.radRandom.TabIndex = 0;
            this.radRandom.TabStop = true;
            this.radRandom.Text = "Random";
            this.radRandom.UseVisualStyleBackColor = true;
            this.radRandom.CheckedChanged += new System.EventHandler(this.HideSaveLabel);
            // 
            // radRepeating
            // 
            this.radRepeating.AutoSize = true;
            this.radRepeating.Location = new System.Drawing.Point(6, 42);
            this.radRepeating.Name = "radRepeating";
            this.radRepeating.Size = new System.Drawing.Size(74, 17);
            this.radRepeating.TabIndex = 1;
            this.radRepeating.Text = "Repeating";
            this.radRepeating.UseVisualStyleBackColor = true;
            this.radRepeating.CheckedChanged += new System.EventHandler(this.HideSaveLabel);
            // 
            // pnlLoad
            // 
            this.pnlLoad.Controls.Add(this.txtPlayOrder);
            this.pnlLoad.Controls.Add(this.label6);
            this.pnlLoad.Controls.Add(this.txtMax2);
            this.pnlLoad.Controls.Add(this.label5);
            this.pnlLoad.Controls.Add(this.label4);
            this.pnlLoad.Controls.Add(this.label3);
            this.pnlLoad.Controls.Add(this.label2);
            this.pnlLoad.Controls.Add(this.lstShows);
            this.pnlLoad.Controls.Add(this.lstSessions);
            this.pnlLoad.Controls.Add(this.btnLoad2);
            this.pnlLoad.Controls.Add(this.btnBack2);
            this.pnlLoad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLoad.Location = new System.Drawing.Point(0, 0);
            this.pnlLoad.Name = "pnlLoad";
            this.pnlLoad.Size = new System.Drawing.Size(292, 324);
            this.pnlLoad.TabIndex = 3;
            this.pnlLoad.Visible = false;
            // 
            // txtPlayOrder
            // 
            this.txtPlayOrder.Location = new System.Drawing.Point(188, 115);
            this.txtPlayOrder.MaxLength = 2;
            this.txtPlayOrder.Name = "txtPlayOrder";
            this.txtPlayOrder.ReadOnly = true;
            this.txtPlayOrder.Size = new System.Drawing.Size(58, 20);
            this.txtPlayOrder.TabIndex = 24;
            this.txtPlayOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(174, 93);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(86, 16);
            this.label6.TabIndex = 23;
            this.label6.Text = "Play Order:";
            // 
            // txtMax2
            // 
            this.txtMax2.Location = new System.Drawing.Point(207, 61);
            this.txtMax2.MaxLength = 2;
            this.txtMax2.Name = "txtMax2";
            this.txtMax2.ReadOnly = true;
            this.txtMax2.Size = new System.Drawing.Size(20, 20);
            this.txtMax2.TabIndex = 22;
            this.txtMax2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(161, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 16);
            this.label5.TabIndex = 21;
            this.label5.Text = "Shows in Loop:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(162, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 16);
            this.label4.TabIndex = 20;
            this.label4.Text = "Max Number of";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(31, 143);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Shows:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Sessions:";
            // 
            // lstShows
            // 
            this.lstShows.FormattingEnabled = true;
            this.lstShows.Location = new System.Drawing.Point(31, 162);
            this.lstShows.Name = "lstShows";
            this.lstShows.Size = new System.Drawing.Size(234, 121);
            this.lstShows.TabIndex = 7;
            // 
            // lstSessions
            // 
            this.lstSessions.FormattingEnabled = true;
            this.lstSessions.Location = new System.Drawing.Point(12, 27);
            this.lstSessions.Name = "lstSessions";
            this.lstSessions.Size = new System.Drawing.Size(132, 108);
            this.lstSessions.TabIndex = 3;
            this.lstSessions.SelectedIndexChanged += new System.EventHandler(this.lstSessions_SelectedIndexChanged);
            // 
            // btnLoad2
            // 
            this.btnLoad2.Location = new System.Drawing.Point(176, 289);
            this.btnLoad2.Name = "btnLoad2";
            this.btnLoad2.Size = new System.Drawing.Size(75, 23);
            this.btnLoad2.TabIndex = 1;
            this.btnLoad2.Text = "Load";
            this.btnLoad2.UseVisualStyleBackColor = true;
            this.btnLoad2.Click += new System.EventHandler(this.btnLoad2_Click);
            // 
            // btnBack2
            // 
            this.btnBack2.Location = new System.Drawing.Point(46, 289);
            this.btnBack2.Name = "btnBack2";
            this.btnBack2.Size = new System.Drawing.Size(75, 23);
            this.btnBack2.TabIndex = 0;
            this.btnBack2.Text = "Back";
            this.btnBack2.UseVisualStyleBackColor = true;
            this.btnBack2.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // MyTV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 324);
            this.Controls.Add(this.pnlCreate);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlLoad);
            this.Name = "MyTV";
            this.Text = "MyTV";
            this.Load += new System.EventHandler(this.MyTV_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlCreate.ResumeLayout(false);
            this.pnlCreate.PerformLayout();
            this.grpPlayOrder.ResumeLayout(false);
            this.grpPlayOrder.PerformLayout();
            this.pnlLoad.ResumeLayout(false);
            this.pnlLoad.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlCreate;
        private System.Windows.Forms.CheckedListBox chkLstShows;
        private System.Windows.Forms.GroupBox grpPlayOrder;
        private System.Windows.Forms.RadioButton radRandom;
        private System.Windows.Forms.RadioButton radRepeating;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblSessionName;
        private System.Windows.Forms.Button btnBack1;
        private System.Windows.Forms.Button btnSpecial;
        private System.Windows.Forms.Button btnMiniSeries;
        private System.Windows.Forms.Button btnFullHour;
        private System.Windows.Forms.Button btnHour;
        private System.Windows.Forms.Button btnSitcom;
        private System.Windows.Forms.Label lblSaved;
        private System.Windows.Forms.CheckBox chkRandom;
        private System.Windows.Forms.TextBox txtMax;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlLoad;
        private System.Windows.Forms.Button btnLoad2;
        private System.Windows.Forms.Button btnBack2;
        private System.Windows.Forms.ListBox lstSessions;
        private System.Windows.Forms.ListBox lstShows;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPlayOrder;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMax2;
    }
}