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
      this.lblCurDate = new System.Windows.Forms.Label();
      this.btnFetchPrevDay = new System.Windows.Forms.Button();
      this.btnFetchNextDay = new System.Windows.Forms.Button();
      this.lblDetails = new System.Windows.Forms.Label();
      this.label1 = new System.Windows.Forms.Label();
      this.dgvDetails = new System.Windows.Forms.DataGridView();
      ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
      this.SuspendLayout();
      // 
      // dtpDate
      // 
      this.dtpDate.Location = new System.Drawing.Point(77, 14);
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
      this.btnFetch.Location = new System.Drawing.Point(305, 12);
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
      this.dgvSummary.Location = new System.Drawing.Point(12, 78);
      this.dgvSummary.Name = "dgvSummary";
      this.dgvSummary.ReadOnly = true;
      this.dgvSummary.RowHeadersVisible = false;
      this.dgvSummary.RowHeadersWidth = 15;
      this.dgvSummary.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
      this.dgvSummary.ScrollBars = System.Windows.Forms.ScrollBars.None;
      this.dgvSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
      this.dgvSummary.Size = new System.Drawing.Size(560, 69);
      this.dgvSummary.TabIndex = 3;
      // 
      // lblCurDate
      // 
      this.lblCurDate.AutoSize = true;
      this.lblCurDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblCurDate.Location = new System.Drawing.Point(12, 51);
      this.lblCurDate.Name = "lblCurDate";
      this.lblCurDate.Size = new System.Drawing.Size(66, 24);
      this.lblCurDate.TabIndex = 4;
      this.lblCurDate.Text = "label1";
      // 
      // btnFetchPrevDay
      // 
      this.btnFetchPrevDay.Location = new System.Drawing.Point(51, 12);
      this.btnFetchPrevDay.Name = "btnFetchPrevDay";
      this.btnFetchPrevDay.Size = new System.Drawing.Size(20, 23);
      this.btnFetchPrevDay.TabIndex = 5;
      this.btnFetchPrevDay.Text = "<";
      this.btnFetchPrevDay.UseVisualStyleBackColor = true;
      this.btnFetchPrevDay.Click += new System.EventHandler(this.btnFetchPrevDay_Click);
      // 
      // btnFetchNextDay
      // 
      this.btnFetchNextDay.Location = new System.Drawing.Point(279, 12);
      this.btnFetchNextDay.Name = "btnFetchNextDay";
      this.btnFetchNextDay.Size = new System.Drawing.Size(20, 23);
      this.btnFetchNextDay.TabIndex = 6;
      this.btnFetchNextDay.Text = ">";
      this.btnFetchNextDay.UseVisualStyleBackColor = true;
      this.btnFetchNextDay.Click += new System.EventHandler(this.btnFetchNextDay_Click);
      // 
      // lblDetails
      // 
      this.lblDetails.AutoSize = true;
      this.lblDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblDetails.Location = new System.Drawing.Point(12, 163);
      this.lblDetails.Name = "lblDetails";
      this.lblDetails.Size = new System.Drawing.Size(52, 16);
      this.lblDetails.TabIndex = 7;
      this.lblDetails.Text = "Details:";
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(537, 14);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(35, 13);
      this.label1.TabIndex = 8;
      this.label1.Text = "label1";
      // 
      // dgvDetails
      // 
      this.dgvDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvDetails.Location = new System.Drawing.Point(12, 182);
      this.dgvDetails.Name = "dgvDetails";
      this.dgvDetails.RowHeadersVisible = false;
      this.dgvDetails.Size = new System.Drawing.Size(560, 256);
      this.dgvDetails.TabIndex = 9;
      // 
      // FrmHistoricalData
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(584, 450);
      this.Controls.Add(this.dgvDetails);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.lblDetails);
      this.Controls.Add(this.btnFetchNextDay);
      this.Controls.Add(this.btnFetchPrevDay);
      this.Controls.Add(this.lblCurDate);
      this.Controls.Add(this.dgvSummary);
      this.Controls.Add(this.btnFetch);
      this.Controls.Add(this.lblDate);
      this.Controls.Add(this.dtpDate);
      this.MinimumSize = new System.Drawing.Size(540, 39);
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
    private System.Windows.Forms.Button btnFetch;
    private System.Windows.Forms.DataGridView dgvSummary;
    private System.Windows.Forms.Label lblCurDate;
    private System.Windows.Forms.Button btnFetchPrevDay;
    private System.Windows.Forms.Button btnFetchNextDay;
    private System.Windows.Forms.Label lblDetails;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.DataGridView dgvDetails;
  }
}

