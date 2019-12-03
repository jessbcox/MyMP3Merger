partial class frmNewSeason
{
    #region Designer Generated Code
    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewSeason));
            this.lblInstructions = new System.Windows.Forms.Label();
            this.txtYears = new System.Windows.Forms.TextBox();
            this.btnAdd4 = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Location = new System.Drawing.Point(12, 9);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(204, 13);
            this.lblInstructions.TabIndex = 0;
            this.lblInstructions.Text = "Enter the years in which the season aired:";
            // 
            // txtYears
            // 
            this.txtYears.Location = new System.Drawing.Point(12, 34);
            this.txtYears.Name = "txtYears";
            this.txtYears.Size = new System.Drawing.Size(260, 20);
            this.txtYears.TabIndex = 1;
            // 
            // btnAdd4
            // 
            this.btnAdd4.Location = new System.Drawing.Point(48, 66);
            this.btnAdd4.Name = "btnAdd4";
            this.btnAdd4.Size = new System.Drawing.Size(75, 23);
            this.btnAdd4.TabIndex = 2;
            this.btnAdd4.Text = "Add";
            this.btnAdd4.UseVisualStyleBackColor = true;
            this.btnAdd4.Click += new System.EventHandler(this.btnAdd4_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(167, 66);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmNewSeason
            // 
            this.AcceptButton = this.btnAdd4;
            this.ClientSize = new System.Drawing.Size(284, 99);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnAdd4);
            this.Controls.Add(this.txtYears);
            this.Controls.Add(this.lblInstructions);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmNewSeason";
            this.Text = "Add Season";
            this.ResumeLayout(false);
            this.PerformLayout();

    }
    #endregion

    private System.Windows.Forms.Label lblInstructions;
    private System.Windows.Forms.TextBox txtYears;
    private System.Windows.Forms.Button btnAdd4;
    private System.Windows.Forms.Button btnCancel;
}