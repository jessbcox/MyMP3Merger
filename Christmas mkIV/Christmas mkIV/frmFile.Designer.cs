partial class frmFile
{
    #region Designer Generated Code

    private void InitializeComponent()
    {
        this.lblFileName = new System.Windows.Forms.Label();
        this.txtFileName = new System.Windows.Forms.TextBox();
        this.btnOK = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblFileName
        // 
        this.lblFileName.AutoSize = true;
        this.lblFileName.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.lblFileName.Location = new System.Drawing.Point(36, 9);
        this.lblFileName.Name = "lblFileName";
        this.lblFileName.Size = new System.Drawing.Size(211, 23);
        this.lblFileName.TabIndex = 0;
        this.lblFileName.Text = "Enter the Name of the File:";
        // 
        // txtFileName
        // 
        this.txtFileName.Location = new System.Drawing.Point(40, 35);
        this.txtFileName.Multiline = true;
        this.txtFileName.Name = "txtFileName";
        this.txtFileName.Size = new System.Drawing.Size(207, 20);
        this.txtFileName.TabIndex = 1;
        // 
        // btnOK
        // 
        this.btnOK.Location = new System.Drawing.Point(55, 72);
        this.btnOK.Name = "btnOK";
        this.btnOK.Size = new System.Drawing.Size(75, 23);
        this.btnOK.TabIndex = 2;
        this.btnOK.Text = "OK";
        this.btnOK.UseVisualStyleBackColor = true;
        this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.Location = new System.Drawing.Point(157, 72);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(75, 23);
        this.btnCancel.TabIndex = 3;
        this.btnCancel.Text = "Cancel";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        // 
        // frmFile
        // 
        this.AcceptButton = this.btnOK;
        this.ClientSize = new System.Drawing.Size(284, 107);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnOK);
        this.Controls.Add(this.txtFileName);
        this.Controls.Add(this.lblFileName);
        this.Name = "frmFile";
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label lblFileName;
    private System.Windows.Forms.TextBox txtFileName;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.Button btnCancel;
}