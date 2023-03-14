namespace HistoricalWeather
{
  partial class FrmStatistics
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
      this.dgvStatistics = new System.Windows.Forms.DataGridView();
      ((System.ComponentModel.ISupportInitialize)(this.dgvStatistics)).BeginInit();
      this.SuspendLayout();
      // 
      // dgvStatistics
      // 
      this.dgvStatistics.AllowUserToAddRows = false;
      this.dgvStatistics.AllowUserToDeleteRows = false;
      this.dgvStatistics.AllowUserToResizeColumns = false;
      this.dgvStatistics.AllowUserToResizeRows = false;
      this.dgvStatistics.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.dgvStatistics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvStatistics.ColumnHeadersVisible = false;
      this.dgvStatistics.Location = new System.Drawing.Point(12, 12);
      this.dgvStatistics.Name = "dgvStatistics";
      this.dgvStatistics.RowHeadersVisible = false;
      this.dgvStatistics.Size = new System.Drawing.Size(220, 289);
      this.dgvStatistics.TabIndex = 0;
      // 
      // FrmStatistics
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(244, 313);
      this.Controls.Add(this.dgvStatistics);
      this.Name = "FrmStatistics";
      this.Text = "FrmStatistics";
      this.Load += new System.EventHandler(this.FrmStatistics_Load);
      ((System.ComponentModel.ISupportInitialize)(this.dgvStatistics)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.DataGridView dgvStatistics;
  }
}