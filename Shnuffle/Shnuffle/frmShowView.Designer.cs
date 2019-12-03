partial class frmShowView
{
    #region Designer Generated Code
    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmShowView));
            this.lblShow = new System.Windows.Forms.Label();
            this.lstDisplay = new System.Windows.Forms.ListBox();
            this.lblSeasons = new System.Windows.Forms.Label();
            this.lblNumberOfSeasons = new System.Windows.Forms.Label();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRandom2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblShow
            // 
            this.lblShow.AutoSize = true;
            this.lblShow.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShow.Location = new System.Drawing.Point(12, 9);
            this.lblShow.Name = "lblShow";
            this.lblShow.Size = new System.Drawing.Size(102, 21);
            this.lblShow.TabIndex = 0;
            this.lblShow.Text = "lblShow";
            // 
            // lstDisplay
            // 
            this.lstDisplay.FormattingEnabled = true;
            this.lstDisplay.Location = new System.Drawing.Point(12, 57);
            this.lstDisplay.Name = "lstDisplay";
            this.lstDisplay.Size = new System.Drawing.Size(260, 95);
            this.lstDisplay.TabIndex = 1;
            // 
            // lblSeasons
            // 
            this.lblSeasons.AutoSize = true;
            this.lblSeasons.Location = new System.Drawing.Point(13, 37);
            this.lblSeasons.Name = "lblSeasons";
            this.lblSeasons.Size = new System.Drawing.Size(83, 13);
            this.lblSeasons.TabIndex = 2;
            this.lblSeasons.Text = "No. of Seasons:";
            // 
            // lblNumberOfSeasons
            // 
            this.lblNumberOfSeasons.AutoSize = true;
            this.lblNumberOfSeasons.Location = new System.Drawing.Point(102, 37);
            this.lblNumberOfSeasons.Name = "lblNumberOfSeasons";
            this.lblNumberOfSeasons.Size = new System.Drawing.Size(106, 13);
            this.lblNumberOfSeasons.TabIndex = 3;
            this.lblNumberOfSeasons.Text = "lblNumberOfSeasons";
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(38, 167);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(83, 23);
            this.btnOpen.TabIndex = 4;
            this.btnOpen.Text = "Open Season";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(38, 230);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(83, 23);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(38, 199);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(83, 23);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add Season";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnRandom2
            // 
            this.btnRandom2.Location = new System.Drawing.Point(164, 167);
            this.btnRandom2.Name = "btnRandom2";
            this.btnRandom2.Size = new System.Drawing.Size(83, 86);
            this.btnRandom2.TabIndex = 7;
            this.btnRandom2.Text = "Get Random Episode From Random Season";
            this.btnRandom2.UseVisualStyleBackColor = true;
            this.btnRandom2.Click += new System.EventHandler(this.btnRandom2_Click);
            // 
            // frmShowView
            // 
            this.AcceptButton = this.btnOpen;
            this.ClientSize = new System.Drawing.Size(284, 274);
            this.Controls.Add(this.btnRandom2);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.lblNumberOfSeasons);
            this.Controls.Add(this.lblSeasons);
            this.Controls.Add(this.lstDisplay);
            this.Controls.Add(this.lblShow);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmShowView";
            this.Text = "View Show";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmShowView_FormClosing);
            this.Load += new System.EventHandler(this.frmShowView_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

    }
    #endregion

    private System.Windows.Forms.Label lblShow;
    private System.Windows.Forms.ListBox lstDisplay;
    private System.Windows.Forms.Label lblSeasons;
    private System.Windows.Forms.Label lblNumberOfSeasons;
    private System.Windows.Forms.Button btnOpen;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnRandom2;
}