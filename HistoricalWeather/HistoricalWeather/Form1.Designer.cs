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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmHistoricalData));
      this.dtpDate = new System.Windows.Forms.DateTimePicker();
      this.lblDate = new System.Windows.Forms.Label();
      this.dgvSummary = new System.Windows.Forms.DataGridView();
      this.lblCurDate = new System.Windows.Forms.Label();
      this.btnFetchPrevDay = new System.Windows.Forms.Button();
      this.btnFetchNextDay = new System.Windows.Forms.Button();
      this.lblDetails = new System.Windows.Forms.Label();
      this.lblNoDetails = new System.Windows.Forms.Label();
      this.dgvDetails = new System.Windows.Forms.DataGridView();
      this.btnMassFetch = new System.Windows.Forms.Button();
      ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
      this.SuspendLayout();
      // 
      // dtpDate
      // 
      this.dtpDate.Location = new System.Drawing.Point(97, 14);
      this.dtpDate.Name = "dtpDate";
      this.dtpDate.Size = new System.Drawing.Size(196, 20);
      this.dtpDate.TabIndex = 3;
      this.dtpDate.Value = new System.DateTime(2023, 1, 18, 0, 9, 25, 0);
      this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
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
      this.dgvSummary.Location = new System.Drawing.Point(12, 78);
      this.dgvSummary.Name = "dgvSummary";
      this.dgvSummary.ReadOnly = true;
      this.dgvSummary.RowHeadersVisible = false;
      this.dgvSummary.RowHeadersWidth = 15;
      this.dgvSummary.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
      this.dgvSummary.ScrollBars = System.Windows.Forms.ScrollBars.None;
      this.dgvSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
      this.dgvSummary.Size = new System.Drawing.Size(580, 69);
      this.dgvSummary.TabIndex = 7;
      // 
      // lblCurDate
      // 
      this.lblCurDate.AutoSize = true;
      this.lblCurDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblCurDate.Location = new System.Drawing.Point(12, 51);
      this.lblCurDate.Name = "lblCurDate";
      this.lblCurDate.Size = new System.Drawing.Size(66, 24);
      this.lblCurDate.TabIndex = 6;
      this.lblCurDate.Text = "label1";
      // 
      // btnFetchPrevDay
      // 
      this.btnFetchPrevDay.Location = new System.Drawing.Point(51, 12);
      this.btnFetchPrevDay.Name = "btnFetchPrevDay";
      this.btnFetchPrevDay.Size = new System.Drawing.Size(40, 23);
      this.btnFetchPrevDay.TabIndex = 2;
      this.btnFetchPrevDay.Text = "<";
      this.btnFetchPrevDay.UseVisualStyleBackColor = true;
      this.btnFetchPrevDay.Click += new System.EventHandler(this.btnFetchPrevDay_Click);
      // 
      // btnFetchNextDay
      // 
      this.btnFetchNextDay.Location = new System.Drawing.Point(299, 12);
      this.btnFetchNextDay.Name = "btnFetchNextDay";
      this.btnFetchNextDay.Size = new System.Drawing.Size(40, 23);
      this.btnFetchNextDay.TabIndex = 4;
      this.btnFetchNextDay.Text = ">";
      this.btnFetchNextDay.UseVisualStyleBackColor = true;
      this.btnFetchNextDay.Click += new System.EventHandler(this.btnFetchNextDay_Click);
      // 
      // lblDetails
      // 
      this.lblDetails.AutoSize = true;
      this.lblDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblDetails.Location = new System.Drawing.Point(12, 163);
      this.lblDetails.Name = "lblDetails";
      this.lblDetails.Size = new System.Drawing.Size(60, 16);
      this.lblDetails.TabIndex = 8;
      this.lblDetails.Text = "Details:";
      // 
      // lblNoDetails
      // 
      this.lblNoDetails.AutoSize = true;
      this.lblNoDetails.ForeColor = System.Drawing.SystemColors.ControlText;
      this.lblNoDetails.Location = new System.Drawing.Point(70, 165);
      this.lblNoDetails.Name = "lblNoDetails";
      this.lblNoDetails.Size = new System.Drawing.Size(35, 13);
      this.lblNoDetails.TabIndex = 10;
      this.lblNoDetails.Text = "label2";
      // 
      // dgvDetails
      // 
      this.dgvDetails.AllowUserToAddRows = false;
      this.dgvDetails.AllowUserToDeleteRows = false;
      this.dgvDetails.AllowUserToResizeColumns = false;
      this.dgvDetails.AllowUserToResizeRows = false;
      this.dgvDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.dgvDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
      this.dgvDetails.Location = new System.Drawing.Point(12, 182);
      this.dgvDetails.Name = "dgvDetails";
      this.dgvDetails.ReadOnly = true;
      this.dgvDetails.RowHeadersVisible = false;
      this.dgvDetails.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
      this.dgvDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
      this.dgvDetails.Size = new System.Drawing.Size(580, 267);
      this.dgvDetails.TabIndex = 9;
      // 
      // btnMassFetch
      // 
      this.btnMassFetch.Location = new System.Drawing.Point(345, 12);
      this.btnMassFetch.Name = "btnMassFetch";
      this.btnMassFetch.Size = new System.Drawing.Size(247, 23);
      this.btnMassFetch.TabIndex = 5;
      this.btnMassFetch.Text = "Mass Fetch";
      this.btnMassFetch.UseVisualStyleBackColor = true;
      this.btnMassFetch.Click += new System.EventHandler(this.btnMassFetch_Click);
      // 
      // FrmHistoricalData
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(604, 461);
      this.Controls.Add(this.btnMassFetch);
      this.Controls.Add(this.dgvDetails);
      this.Controls.Add(this.lblNoDetails);
      this.Controls.Add(this.lblDetails);
      this.Controls.Add(this.btnFetchNextDay);
      this.Controls.Add(this.btnFetchPrevDay);
      this.Controls.Add(this.lblCurDate);
      this.Controls.Add(this.dgvSummary);
      this.Controls.Add(this.lblDate);
      this.Controls.Add(this.dtpDate);
      this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
      this.MinimumSize = new System.Drawing.Size(620, 500);
      this.Name = "FrmHistoricalData";
      this.Text = "Historical Data";
      this.Load += new System.EventHandler(this.FrmHistoricalData_Load);
      ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DataGridView dgvSummary;
    private System.Windows.Forms.Label lblCurDate;
    private System.Windows.Forms.Button btnFetchPrevDay;
    private System.Windows.Forms.Button btnFetchNextDay;
    private System.Windows.Forms.Label lblDetails;
    private System.Windows.Forms.Label lblNoDetails;
    private System.Windows.Forms.DataGridView dgvDetails;
    private System.Windows.Forms.Button btnMassFetch;
  }
}

