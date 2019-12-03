partial class frmNewEpisode
{
    #region
    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewEpisode));
            this.lblName = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblSyn = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtDate = new System.Windows.Forms.TextBox();
            this.rtfSyn = new System.Windows.Forms.RichTextBox();
            this.btnAdd5 = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 9);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(79, 13);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Episode Name:";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 57);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(48, 13);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Air Date:";
            // 
            // lblSyn
            // 
            this.lblSyn.AutoSize = true;
            this.lblSyn.Location = new System.Drawing.Point(12, 105);
            this.lblSyn.Name = "lblSyn";
            this.lblSyn.Size = new System.Drawing.Size(173, 13);
            this.lblSyn.TabIndex = 4;
            this.lblSyn.Text = "Synopsis: (Do not use tab or return)";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(15, 25);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(257, 20);
            this.txtName.TabIndex = 5;
            // 
            // txtDate
            // 
            this.txtDate.Location = new System.Drawing.Point(15, 73);
            this.txtDate.Name = "txtDate";
            this.txtDate.Size = new System.Drawing.Size(257, 20);
            this.txtDate.TabIndex = 6;
            // 
            // rtfSyn
            // 
            this.rtfSyn.Location = new System.Drawing.Point(12, 121);
            this.rtfSyn.Name = "rtfSyn";
            this.rtfSyn.Size = new System.Drawing.Size(260, 59);
            this.rtfSyn.TabIndex = 9;
            this.rtfSyn.Text = "";
            // 
            // btnAdd5
            // 
            this.btnAdd5.Location = new System.Drawing.Point(43, 191);
            this.btnAdd5.Name = "btnAdd5";
            this.btnAdd5.Size = new System.Drawing.Size(75, 23);
            this.btnAdd5.TabIndex = 10;
            this.btnAdd5.Text = "Add";
            this.btnAdd5.UseVisualStyleBackColor = true;
            this.btnAdd5.Click += new System.EventHandler(this.btnAdd5_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(166, 191);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmNewEpisode
            // 
            this.AcceptButton = this.btnAdd5;
            this.ClientSize = new System.Drawing.Size(284, 223);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnAdd5);
            this.Controls.Add(this.rtfSyn);
            this.Controls.Add(this.txtDate);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblSyn);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmNewEpisode";
            this.Text = "Add Episode";
            this.Load += new System.EventHandler(this.frmNewEpisode_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

    }
    #endregion

    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.Label lblSyn;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.TextBox txtDate;
    private System.Windows.Forms.RichTextBox rtfSyn;
    private System.Windows.Forms.Button btnAdd5;
    private System.Windows.Forms.Button btnCancel;
}