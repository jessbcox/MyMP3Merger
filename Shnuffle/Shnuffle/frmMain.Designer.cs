partial class frmMain
{
    #region Designer Generated Code
    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.txtShowName = new System.Windows.Forms.TextBox();
            this.btnOpenShow = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnRandom = new System.Windows.Forms.Button();
            this.lblShowName = new System.Windows.Forms.Label();
            this.btnDisplayShows = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtShowName
            // 
            this.txtShowName.Location = new System.Drawing.Point(68, 45);
            this.txtShowName.Name = "txtShowName";
            this.txtShowName.Size = new System.Drawing.Size(147, 20);
            this.txtShowName.TabIndex = 1;
            // 
            // btnOpenShow
            // 
            this.btnOpenShow.Location = new System.Drawing.Point(46, 81);
            this.btnOpenShow.Name = "btnOpenShow";
            this.btnOpenShow.Size = new System.Drawing.Size(78, 34);
            this.btnOpenShow.TabIndex = 3;
            this.btnOpenShow.Text = "Open Show Profile";
            this.btnOpenShow.UseVisualStyleBackColor = true;
            this.btnOpenShow.Click += new System.EventHandler(this.btnOpenShow_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(161, 81);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 34);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnRandom
            // 
            this.btnRandom.Location = new System.Drawing.Point(87, 170);
            this.btnRandom.Name = "btnRandom";
            this.btnRandom.Size = new System.Drawing.Size(110, 49);
            this.btnRandom.TabIndex = 5;
            this.btnRandom.Text = "Get Random Episode From Random Show";
            this.btnRandom.UseVisualStyleBackColor = true;
            this.btnRandom.Click += new System.EventHandler(this.btnRandom_Click);
            // 
            // lblShowName
            // 
            this.lblShowName.AutoSize = true;
            this.lblShowName.Location = new System.Drawing.Point(77, 18);
            this.lblShowName.Name = "lblShowName";
            this.lblShowName.Size = new System.Drawing.Size(131, 13);
            this.lblShowName.TabIndex = 7;
            this.lblShowName.Text = "Enter the name of a show:";
            // 
            // btnDisplayShows
            // 
            this.btnDisplayShows.Location = new System.Drawing.Point(87, 131);
            this.btnDisplayShows.Name = "btnDisplayShows";
            this.btnDisplayShows.Size = new System.Drawing.Size(110, 23);
            this.btnDisplayShows.TabIndex = 8;
            this.btnDisplayShows.Text = "Display Show List";
            this.btnDisplayShows.UseVisualStyleBackColor = true;
            this.btnDisplayShows.Click += new System.EventHandler(this.btnDisplayShows_Click);
            // 
            // frmMain
            // 
            this.AcceptButton = this.btnOpenShow;
            this.ClientSize = new System.Drawing.Size(284, 234);
            this.Controls.Add(this.btnDisplayShows);
            this.Controls.Add(this.lblShowName);
            this.Controls.Add(this.btnRandom);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnOpenShow);
            this.Controls.Add(this.txtShowName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMain";
            this.Text = "Shnuffle";
            this.ResumeLayout(false);
            this.PerformLayout();

    }
    #endregion

    private System.Windows.Forms.TextBox txtShowName;
    private System.Windows.Forms.Button btnOpenShow;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Button btnRandom;
    private System.Windows.Forms.Label lblShowName;
    private System.Windows.Forms.Button btnDisplayShows;

}