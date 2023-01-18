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
      this.dgvSummary = new System.Windows.Forms.DataGridView();
      ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
      this.SuspendLayout();
      // 
      // dtpDate
      // 
      this.dtpDate.Location = new System.Drawing.Point(51, 14);
      this.dtpDate.Name = "dtpDate";
      this.dtpDate.Size = new System.Drawing.Size(196, 20);
      this.dtpDate.TabIndex = 0;
      this.dtpDate.Value = new System.DateTime(2023, 1, 18, 0, 9, 25, 0);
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
      this.btnFetch.Location = new System.Drawing.Point(253, 12);
      this.btnFetch.Name = "btnFetch";
      this.btnFetch.Size = new System.Drawing.Size(75, 23);
      this.btnFetch.TabIndex = 2;
      this.btnFetch.Text = "Fetch Data";
      this.btnFetch.UseVisualStyleBackColor = true;
      this.btnFetch.Click += new System.EventHandler(this.btnFetch_Click);
      // 
      // dgvSummary
      // 
      this.dgvSummary.AllowUserToAddRows = false;
      this.dgvSummary.AllowUserToDeleteRows = false;
      this.dgvSummary.AllowUserToResizeColumns = false;
      this.dgvSummary.AllowUserToResizeRows = false;
      this.dgvSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.dgvSummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.dgvSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
      this.dgvSummary.Enabled = false;
      this.dgvSummary.Location = new System.Drawing.Point(12, 41);
      this.dgvSummary.Name = "dgvSummary";
      this.dgvSummary.ReadOnly = true;
      this.dgvSummary.RowHeadersVisible = false;
      this.dgvSummary.RowHeadersWidth = 15;
      this.dgvSummary.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
      this.dgvSummary.ScrollBars = System.Windows.Forms.ScrollBars.None;
      this.dgvSummary.Size = new System.Drawing.Size(500, 75);
      this.dgvSummary.TabIndex = 3;
      // 
      // FrmHistoricalData
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(524, 450);
      this.Controls.Add(this.dgvSummary);
      this.Controls.Add(this.btnFetch);
      this.Controls.Add(this.lblDate);
      this.Controls.Add(this.dtpDate);
      this.MinimumSize = new System.Drawing.Size(540, 0);
      this.Name = "FrmHistoricalData";
      this.Text = "Historical Data";
      ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.Button btnFetch;
    private System.Windows.Forms.DataGridView dgvSummary;
  }
}

