partial class frmUpdateEpisode
{
    #region Designer Generated Code
    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUpdateEpisode));
            this.lblName = new System.Windows.Forms.Label();
            this.lblAir2 = new System.Windows.Forms.Label();
            this.lblSyn2 = new System.Windows.Forms.Label();
            this.txtName2 = new System.Windows.Forms.TextBox();
            this.txtAir = new System.Windows.Forms.TextBox();
            this.rtfSyn2 = new System.Windows.Forms.RichTextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 9);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(79, 13);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Episode Name:";
            // 
            // lblAir2
            // 
            this.lblAir2.AutoSize = true;
            this.lblAir2.Location = new System.Drawing.Point(12, 57);
            this.lblAir2.Name = "lblAir2";
            this.lblAir2.Size = new System.Drawing.Size(48, 13);
            this.lblAir2.TabIndex = 1;
            this.lblAir2.Text = "Air Date:";
            // 
            // lblSyn2
            // 
            this.lblSyn2.AutoSize = true;
            this.lblSyn2.Location = new System.Drawing.Point(12, 105);
            this.lblSyn2.Name = "lblSyn2";
            this.lblSyn2.Size = new System.Drawing.Size(173, 13);
            this.lblSyn2.TabIndex = 2;
            this.lblSyn2.Text = "Synopsis: (Do not use tab or return)";
            // 
            // txtName2
            // 
            this.txtName2.Location = new System.Drawing.Point(12, 25);
            this.txtName2.Name = "txtName2";
            this.txtName2.Size = new System.Drawing.Size(260, 20);
            this.txtName2.TabIndex = 3;
            // 
            // txtAir
            // 
            this.txtAir.Location = new System.Drawing.Point(12, 73);
            this.txtAir.Name = "txtAir";
            this.txtAir.Size = new System.Drawing.Size(260, 20);
            this.txtAir.TabIndex = 4;
            // 
            // rtfSyn2
            // 
            this.rtfSyn2.Location = new System.Drawing.Point(12, 121);
            this.rtfSyn2.Name = "rtfSyn2";
            this.rtfSyn2.Size = new System.Drawing.Size(260, 59);
            this.rtfSyn2.TabIndex = 11;
            this.rtfSyn2.Text = "";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(43, 191);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 12;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(166, 191);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmUpdateEpisode
            // 
            this.ClientSize = new System.Drawing.Size(284, 224);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.rtfSyn2);
            this.Controls.Add(this.txtAir);
            this.Controls.Add(this.txtName2);
            this.Controls.Add(this.lblSyn2);
            this.Controls.Add(this.lblAir2);
            this.Controls.Add(this.lblName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmUpdateEpisode";
            this.Text = "Update Episode";
            this.Load += new System.EventHandler(this.frmUpdateEpisode_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

    }
    #endregion

    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblAir2;
    private System.Windows.Forms.Label lblSyn2;
    private System.Windows.Forms.TextBox txtName2;
    private System.Windows.Forms.TextBox txtAir;
    private System.Windows.Forms.RichTextBox rtfSyn2;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnCancel;
}