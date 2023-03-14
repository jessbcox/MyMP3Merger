namespace HistoricalWeather
{
  partial class FrmYear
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
      this.cmbYear = new System.Windows.Forms.ComboBox();
      this.lblSelectYear = new System.Windows.Forms.Label();
      this.btnGo = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // cmbYear
      // 
      this.cmbYear.FormattingEnabled = true;
      this.cmbYear.Location = new System.Drawing.Point(60, 40);
      this.cmbYear.Name = "cmbYear";
      this.cmbYear.Size = new System.Drawing.Size(54, 21);
      this.cmbYear.TabIndex = 0;
      // 
      // lblSelectYear
      // 
      this.lblSelectYear.AutoSize = true;
      this.lblSelectYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblSelectYear.Location = new System.Drawing.Point(61, 17);
      this.lblSelectYear.Name = "lblSelectYear";
      this.lblSelectYear.Size = new System.Drawing.Size(52, 20);
      this.lblSelectYear.TabIndex = 1;
      this.lblSelectYear.Text = "Year:";
      // 
      // btnGo
      // 
      this.btnGo.Location = new System.Drawing.Point(50, 67);
      this.btnGo.Name = "btnGo";
      this.btnGo.Size = new System.Drawing.Size(75, 23);
      this.btnGo.TabIndex = 2;
      this.btnGo.Text = "Go";
      this.btnGo.UseVisualStyleBackColor = true;
      this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
      // 
      // FrmYear
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(169, 111);
      this.Controls.Add(this.btnGo);
      this.Controls.Add(this.lblSelectYear);
      this.Controls.Add(this.cmbYear);
      this.Name = "FrmYear";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.ComboBox cmbYear;
    private System.Windows.Forms.Label lblSelectYear;
    private System.Windows.Forms.Button btnGo;
  }
}