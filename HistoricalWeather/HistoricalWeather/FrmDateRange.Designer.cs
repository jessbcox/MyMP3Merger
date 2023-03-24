namespace HistoricalWeather
{
  partial class FrmDateRange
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
      this.btnGo = new System.Windows.Forms.Button();
      this.rbYear = new System.Windows.Forms.RadioButton();
      this.gbRangeType = new System.Windows.Forms.GroupBox();
      this.rbMonth = new System.Windows.Forms.RadioButton();
      this.rbCustom = new System.Windows.Forms.RadioButton();
      this.dtpYear = new System.Windows.Forms.DateTimePicker();
      this.lblYear = new System.Windows.Forms.Label();
      this.pnlYear = new System.Windows.Forms.Panel();
      this.pnlMonth = new System.Windows.Forms.Panel();
      this.dtpMonth = new System.Windows.Forms.DateTimePicker();
      this.lblMonth = new System.Windows.Forms.Label();
      this.pnlCustom = new System.Windows.Forms.Panel();
      this.lblFrom = new System.Windows.Forms.Label();
      this.lblTo = new System.Windows.Forms.Label();
      this.dtpFrom = new System.Windows.Forms.DateTimePicker();
      this.dtpTo = new System.Windows.Forms.DateTimePicker();
      this.gbRangeType.SuspendLayout();
      this.pnlYear.SuspendLayout();
      this.pnlMonth.SuspendLayout();
      this.pnlCustom.SuspendLayout();
      this.SuspendLayout();
      // 
      // btnGo
      // 
      this.btnGo.Location = new System.Drawing.Point(56, 115);
      this.btnGo.Name = "btnGo";
      this.btnGo.Size = new System.Drawing.Size(75, 23);
      this.btnGo.TabIndex = 6;
      this.btnGo.Text = "Go";
      this.btnGo.UseVisualStyleBackColor = true;
      this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
      // 
      // rbYear
      // 
      this.rbYear.AutoSize = true;
      this.rbYear.Checked = true;
      this.rbYear.Location = new System.Drawing.Point(6, 19);
      this.rbYear.Name = "rbYear";
      this.rbYear.Size = new System.Drawing.Size(47, 17);
      this.rbYear.TabIndex = 2;
      this.rbYear.TabStop = true;
      this.rbYear.Text = "Year";
      this.rbYear.UseVisualStyleBackColor = true;
      this.rbYear.CheckedChanged += new System.EventHandler(this.RadioCheckedChanged);
      // 
      // gbRangeType
      // 
      this.gbRangeType.Controls.Add(this.rbCustom);
      this.gbRangeType.Controls.Add(this.rbMonth);
      this.gbRangeType.Controls.Add(this.rbYear);
      this.gbRangeType.Location = new System.Drawing.Point(12, 12);
      this.gbRangeType.Name = "gbRangeType";
      this.gbRangeType.Size = new System.Drawing.Size(186, 42);
      this.gbRangeType.TabIndex = 1;
      this.gbRangeType.TabStop = false;
      this.gbRangeType.Text = "Range Type";
      // 
      // rbMonth
      // 
      this.rbMonth.AutoSize = true;
      this.rbMonth.Location = new System.Drawing.Point(59, 19);
      this.rbMonth.Name = "rbMonth";
      this.rbMonth.Size = new System.Drawing.Size(55, 17);
      this.rbMonth.TabIndex = 3;
      this.rbMonth.Text = "Month";
      this.rbMonth.UseVisualStyleBackColor = true;
      this.rbMonth.CheckedChanged += new System.EventHandler(this.RadioCheckedChanged);
      // 
      // rbCustom
      // 
      this.rbCustom.AutoSize = true;
      this.rbCustom.Location = new System.Drawing.Point(120, 19);
      this.rbCustom.Name = "rbCustom";
      this.rbCustom.Size = new System.Drawing.Size(60, 17);
      this.rbCustom.TabIndex = 4;
      this.rbCustom.Text = "Custom";
      this.rbCustom.UseVisualStyleBackColor = true;
      // 
      // dtpYear
      // 
      this.dtpYear.CustomFormat = "yyyy";
      this.dtpYear.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
      this.dtpYear.Location = new System.Drawing.Point(41, 0);
      this.dtpYear.Name = "dtpYear";
      this.dtpYear.ShowUpDown = true;
      this.dtpYear.Size = new System.Drawing.Size(61, 20);
      this.dtpYear.TabIndex = 7;
      // 
      // lblYear
      // 
      this.lblYear.AutoSize = true;
      this.lblYear.Location = new System.Drawing.Point(3, 3);
      this.lblYear.Name = "lblYear";
      this.lblYear.Size = new System.Drawing.Size(32, 13);
      this.lblYear.TabIndex = 8;
      this.lblYear.Text = "Year:";
      // 
      // pnlYear
      // 
      this.pnlYear.Controls.Add(this.dtpYear);
      this.pnlYear.Controls.Add(this.lblYear);
      this.pnlYear.Location = new System.Drawing.Point(12, 60);
      this.pnlYear.Name = "pnlYear";
      this.pnlYear.Size = new System.Drawing.Size(186, 49);
      this.pnlYear.TabIndex = 10;
      // 
      // pnlMonth
      // 
      this.pnlMonth.Controls.Add(this.dtpMonth);
      this.pnlMonth.Controls.Add(this.lblMonth);
      this.pnlMonth.Location = new System.Drawing.Point(12, 60);
      this.pnlMonth.Name = "pnlMonth";
      this.pnlMonth.Size = new System.Drawing.Size(186, 49);
      this.pnlMonth.TabIndex = 11;
      this.pnlMonth.Visible = false;
      // 
      // dtpMonth
      // 
      this.dtpMonth.CustomFormat = "MMMM yyyy";
      this.dtpMonth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
      this.dtpMonth.Location = new System.Drawing.Point(49, 0);
      this.dtpMonth.Name = "dtpMonth";
      this.dtpMonth.Size = new System.Drawing.Size(120, 20);
      this.dtpMonth.TabIndex = 10;
      // 
      // lblMonth
      // 
      this.lblMonth.AutoSize = true;
      this.lblMonth.Location = new System.Drawing.Point(3, 3);
      this.lblMonth.Name = "lblMonth";
      this.lblMonth.Size = new System.Drawing.Size(40, 13);
      this.lblMonth.TabIndex = 11;
      this.lblMonth.Text = "Month:";
      // 
      // pnlCustom
      // 
      this.pnlCustom.Controls.Add(this.dtpTo);
      this.pnlCustom.Controls.Add(this.lblTo);
      this.pnlCustom.Controls.Add(this.lblFrom);
      this.pnlCustom.Controls.Add(this.dtpFrom);
      this.pnlCustom.Location = new System.Drawing.Point(12, 60);
      this.pnlCustom.Name = "pnlCustom";
      this.pnlCustom.Size = new System.Drawing.Size(186, 49);
      this.pnlCustom.TabIndex = 11;
      this.pnlCustom.Visible = false;
      // 
      // lblFrom
      // 
      this.lblFrom.AutoSize = true;
      this.lblFrom.Location = new System.Drawing.Point(3, 3);
      this.lblFrom.Name = "lblFrom";
      this.lblFrom.Size = new System.Drawing.Size(33, 13);
      this.lblFrom.TabIndex = 0;
      this.lblFrom.Text = "From:";
      // 
      // lblTo
      // 
      this.lblTo.AutoSize = true;
      this.lblTo.Location = new System.Drawing.Point(3, 29);
      this.lblTo.Name = "lblTo";
      this.lblTo.Size = new System.Drawing.Size(23, 13);
      this.lblTo.TabIndex = 1;
      this.lblTo.Text = "To:";
      // 
      // dtpFrom
      // 
      this.dtpFrom.CustomFormat = "MMMM dd, yyyy";
      this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
      this.dtpFrom.Location = new System.Drawing.Point(42, 0);
      this.dtpFrom.Name = "dtpFrom";
      this.dtpFrom.Size = new System.Drawing.Size(141, 20);
      this.dtpFrom.TabIndex = 12;
      // 
      // dtpTo
      // 
      this.dtpTo.CustomFormat = "MMMM dd, yyyy";
      this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
      this.dtpTo.Location = new System.Drawing.Point(42, 26);
      this.dtpTo.Name = "dtpTo";
      this.dtpTo.Size = new System.Drawing.Size(141, 20);
      this.dtpTo.TabIndex = 13;
      // 
      // FrmDateRange
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(210, 150);
      this.Controls.Add(this.gbRangeType);
      this.Controls.Add(this.btnGo);
      this.Controls.Add(this.pnlYear);
      this.Controls.Add(this.pnlMonth);
      this.Controls.Add(this.pnlCustom);
      this.Name = "FrmDateRange";
      this.Text = "Select Date Range";
      this.gbRangeType.ResumeLayout(false);
      this.gbRangeType.PerformLayout();
      this.pnlYear.ResumeLayout(false);
      this.pnlYear.PerformLayout();
      this.pnlMonth.ResumeLayout(false);
      this.pnlMonth.PerformLayout();
      this.pnlCustom.ResumeLayout(false);
      this.pnlCustom.PerformLayout();
      this.ResumeLayout(false);

    }

    #endregion
    private System.Windows.Forms.Button btnGo;
    private System.Windows.Forms.RadioButton rbYear;
    private System.Windows.Forms.GroupBox gbRangeType;
    private System.Windows.Forms.RadioButton rbCustom;
    private System.Windows.Forms.RadioButton rbMonth;
    private System.Windows.Forms.DateTimePicker dtpYear;
    private System.Windows.Forms.Label lblYear;
    private System.Windows.Forms.Panel pnlYear;
    private System.Windows.Forms.Panel pnlMonth;
    private System.Windows.Forms.DateTimePicker dtpMonth;
    private System.Windows.Forms.Label lblMonth;
    private System.Windows.Forms.Panel pnlCustom;
    private System.Windows.Forms.DateTimePicker dtpTo;
    private System.Windows.Forms.Label lblTo;
    private System.Windows.Forms.Label lblFrom;
    private System.Windows.Forms.DateTimePicker dtpFrom;
  }
}