public partial class frmEpisodeView
{
    #region Designer Generated Code
    public void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEpisodeView));
            this.lblEpisodeShow = new System.Windows.Forms.Label();
            this.lblEpName = new System.Windows.Forms.Label();
            this.lblAir = new System.Windows.Forms.Label();
            this.lblAirDate = new System.Windows.Forms.Label();
            this.lstDisplay3 = new System.Windows.Forms.ListBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAdd3 = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.rtfSynopsis = new System.Windows.Forms.RichTextBox();
            this.lblEpisodeSeason = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblEpisodeShow
            // 
            this.lblEpisodeShow.AutoSize = true;
            this.lblEpisodeShow.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEpisodeShow.Location = new System.Drawing.Point(12, 9);
            this.lblEpisodeShow.Name = "lblEpisodeShow";
            this.lblEpisodeShow.Size = new System.Drawing.Size(182, 21);
            this.lblEpisodeShow.TabIndex = 0;
            this.lblEpisodeShow.Text = "lblEpisodeShow";
            // 
            // lblEpName
            // 
            this.lblEpName.AutoSize = true;
            this.lblEpName.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEpName.Location = new System.Drawing.Point(13, 56);
            this.lblEpName.MaximumSize = new System.Drawing.Size(275, 0);
            this.lblEpName.Name = "lblEpName";
            this.lblEpName.Size = new System.Drawing.Size(83, 14);
            this.lblEpName.TabIndex = 1;
            this.lblEpName.Text = "lblEpName";
            // 
            // lblAir
            // 
            this.lblAir.AutoSize = true;
            this.lblAir.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAir.Location = new System.Drawing.Point(298, 37);
            this.lblAir.Name = "lblAir";
            this.lblAir.Size = new System.Drawing.Size(69, 14);
            this.lblAir.TabIndex = 2;
            this.lblAir.Text = "Air Date:";
            // 
            // lblAirDate
            // 
            this.lblAirDate.AutoSize = true;
            this.lblAirDate.Font = new System.Drawing.Font("Copperplate Gothic Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAirDate.Location = new System.Drawing.Point(298, 56);
            this.lblAirDate.Name = "lblAirDate";
            this.lblAirDate.Size = new System.Drawing.Size(84, 14);
            this.lblAirDate.TabIndex = 3;
            this.lblAirDate.Text = "lblAirDate";
            // 
            // lstDisplay3
            // 
            this.lstDisplay3.FormattingEnabled = true;
            this.lstDisplay3.Location = new System.Drawing.Point(221, 73);
            this.lstDisplay3.Name = "lstDisplay3";
            this.lstDisplay3.Size = new System.Drawing.Size(175, 95);
            this.lstDisplay3.TabIndex = 4;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(65, 178);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(98, 23);
            this.btnUpdate.TabIndex = 8;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(246, 212);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(98, 23);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAdd3
            // 
            this.btnAdd3.Location = new System.Drawing.Point(246, 178);
            this.btnAdd3.Name = "btnAdd3";
            this.btnAdd3.Size = new System.Drawing.Size(98, 23);
            this.btnAdd3.TabIndex = 10;
            this.btnAdd3.Text = "Add Character";
            this.btnAdd3.UseVisualStyleBackColor = true;
            this.btnAdd3.Click += new System.EventHandler(this.btnAdd3_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(65, 212);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(98, 23);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "Delete Character";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // rtfSynopsis
            // 
            this.rtfSynopsis.Location = new System.Drawing.Point(12, 73);
            this.rtfSynopsis.Name = "rtfSynopsis";
            this.rtfSynopsis.ReadOnly = true;
            this.rtfSynopsis.Size = new System.Drawing.Size(176, 95);
            this.rtfSynopsis.TabIndex = 12;
            this.rtfSynopsis.Text = "";
            // 
            // lblEpisodeSeason
            // 
            this.lblEpisodeSeason.AutoSize = true;
            this.lblEpisodeSeason.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEpisodeSeason.Location = new System.Drawing.Point(12, 30);
            this.lblEpisodeSeason.Name = "lblEpisodeSeason";
            this.lblEpisodeSeason.Size = new System.Drawing.Size(200, 21);
            this.lblEpisodeSeason.TabIndex = 13;
            this.lblEpisodeSeason.Text = "lblEpisodeSeason";
            // 
            // frmEpisodeView
            // 
            this.ClientSize = new System.Drawing.Size(408, 247);
            this.Controls.Add(this.lblEpisodeSeason);
            this.Controls.Add(this.rtfSynopsis);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd3);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.lstDisplay3);
            this.Controls.Add(this.lblAirDate);
            this.Controls.Add(this.lblAir);
            this.Controls.Add(this.lblEpName);
            this.Controls.Add(this.lblEpisodeShow);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmEpisodeView";
            this.Text = "View Episode";
            this.Load += new System.EventHandler(this.frmEpisodeView_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

    }
    #endregion

    private System.Windows.Forms.Label lblEpisodeShow;
    private System.Windows.Forms.Label lblEpName;
    private System.Windows.Forms.Label lblAir;
    private System.Windows.Forms.Label lblAirDate;
    private System.Windows.Forms.ListBox lstDisplay3;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Button btnAdd3;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.RichTextBox rtfSynopsis;
    private System.Windows.Forms.Label lblEpisodeSeason;
}