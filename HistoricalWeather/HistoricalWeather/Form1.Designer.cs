namespace HistoricalWeather
{
  partial class FrmHistoricalData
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
      this.dtpDate = new System.Windows.Forms.DateTimePicker();
      this.lblDate = new System.Windows.Forms.Label();
      this.btnFetch = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // dtpDate
      // 
      this.dtpDate.Location = new System.Drawing.Point(51, 14);
      this.dtpDate.Name = "dtpDate";
      this.dtpDate.Size = new System.Drawing.Size(200, 20);
      this.dtpDate.TabIndex = 0;
      this.dtpDate.Value = new System.DateTime(2022, 9, 6, 16, 37, 0, 0);
      // 
      // lblDate
      // 
      this.lblDate.AutoSize = true;
      this.lblDate.Location = new System.Drawing.Point(12, 17);
      this.lblDate.Name = "lblDate";
      this.lblDate.Size = new System.Drawing.Size(33, 13);
      this.lblDate.TabIndex = 1;
      this.lblDate.Text = "Date:";
      // 
      // btnFetch
      // 
      this.btnFetch.Location = new System.Drawing.Point(257, 12);
      this.btnFetch.Name = "btnFetch";
      this.btnFetch.Size = new System.Drawing.Size(75, 23);
      this.btnFetch.TabIndex = 2;
      this.btnFetch.Text = "Fetch Data";
      this.btnFetch.UseVisualStyleBackColor = true;
      this.btnFetch.Click += new System.EventHandler(this.btnFetch_Click);
      // 
      // FrmHistoricalData
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(344, 450);
      this.Controls.Add(this.btnFetch);
      this.Controls.Add(this.lblDate);
      this.Controls.Add(this.dtpDate);
      this.Name = "FrmHistoricalData";
      this.Text = "Historical Data";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.Button btnFetch;
  }
}

