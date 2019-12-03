partial class frmSeasonView
{
    #region Designer Generated Code
    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSeasonView));
            this.lblSeason = new System.Windows.Forms.Label();
            this.lblNumberOfEpisodes = new System.Windows.Forms.Label();
            this.lblEpisodes = new System.Windows.Forms.Label();
            this.lstDisplay2 = new System.Windows.Forms.ListBox();
            this.btnOpen2 = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAdd2 = new System.Windows.Forms.Button();
            this.btnRandom3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblSeason
            // 
            this.lblSeason.AutoSize = true;
            this.lblSeason.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeason.Location = new System.Drawing.Point(12, 9);
            this.lblSeason.Name = "lblSeason";
            this.lblSeason.Size = new System.Drawing.Size(120, 21);
            this.lblSeason.TabIndex = 1;
            this.lblSeason.Text = "lblSeason";
            // 
            // lblNumberOfEpisodes
            // 
            this.lblNumberOfEpisodes.AutoSize = true;
            this.lblNumberOfEpisodes.Location = new System.Drawing.Point(102, 37);
            this.lblNumberOfEpisodes.Name = "lblNumberOfEpisodes";
            this.lblNumberOfEpisodes.Size = new System.Drawing.Size(108, 13);
            this.lblNumberOfEpisodes.TabIndex = 5;
            this.lblNumberOfEpisodes.Text = "lblNumberOfEpisodes";
            // 
            // lblEpisodes
            // 
            this.lblEpisodes.AutoSize = true;
            this.lblEpisodes.Location = new System.Drawing.Point(13, 37);
            this.lblEpisodes.Name = "lblEpisodes";
            this.lblEpisodes.Size = new System.Drawing.Size(85, 13);
            this.lblEpisodes.TabIndex = 4;
            this.lblEpisodes.Text = "No. of Episodes:";
            // 
            // lstDisplay2
            // 
            this.lstDisplay2.FormattingEnabled = true;
            this.lstDisplay2.Location = new System.Drawing.Point(12, 57);
            this.lstDisplay2.Name = "lstDisplay2";
            this.lstDisplay2.Size = new System.Drawing.Size(384, 121);
            this.lstDisplay2.TabIndex = 6;
            // 
            // btnOpen2
            // 
            this.btnOpen2.Location = new System.Drawing.Point(12, 194);
            this.btnOpen2.Name = "btnOpen2";
            this.btnOpen2.Size = new System.Drawing.Size(86, 36);
            this.btnOpen2.TabIndex = 7;
            this.btnOpen2.Text = "Open Episode";
            this.btnOpen2.UseVisualStyleBackColor = true;
            this.btnOpen2.Click += new System.EventHandler(this.btnOpen2_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(309, 194);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(86, 36);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAdd2
            // 
            this.btnAdd2.Location = new System.Drawing.Point(111, 194);
            this.btnAdd2.Name = "btnAdd2";
            this.btnAdd2.Size = new System.Drawing.Size(86, 36);
            this.btnAdd2.TabIndex = 9;
            this.btnAdd2.Text = "Add Episode";
            this.btnAdd2.UseVisualStyleBackColor = true;
            this.btnAdd2.Click += new System.EventHandler(this.btnAdd2_Click);
            // 
            // btnRandom3
            // 
            this.btnRandom3.Location = new System.Drawing.Point(210, 194);
            this.btnRandom3.Name = "btnRandom3";
            this.btnRandom3.Size = new System.Drawing.Size(86, 36);
            this.btnRandom3.TabIndex = 10;
            this.btnRandom3.Text = "Get Random Episode";
            this.btnRandom3.UseVisualStyleBackColor = true;
            this.btnRandom3.Click += new System.EventHandler(this.btnRandom3_Click);
            // 
            // frmSeasonView
            // 
            this.AcceptButton = this.btnOpen2;
            this.ClientSize = new System.Drawing.Size(408, 245);
            this.Controls.Add(this.btnRandom3);
            this.Controls.Add(this.btnAdd2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnOpen2);
            this.Controls.Add(this.lstDisplay2);
            this.Controls.Add(this.lblNumberOfEpisodes);
            this.Controls.Add(this.lblEpisodes);
            this.Controls.Add(this.lblSeason);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSeasonView";
            this.Text = "View Season";
            this.Load += new System.EventHandler(this.frmSeasonView_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

    }
    #endregion

    private System.Windows.Forms.Label lblSeason;
    private System.Windows.Forms.Label lblNumberOfEpisodes;
    private System.Windows.Forms.Label lblEpisodes;
    private System.Windows.Forms.ListBox lstDisplay2;
    private System.Windows.Forms.Button btnOpen2;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Button btnAdd2;
    private System.Windows.Forms.Button btnRandom3;

}