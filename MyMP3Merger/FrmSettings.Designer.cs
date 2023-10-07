using Microsoft.WindowsAPICodePack.Dialogs;

namespace MyMP3Merger
{
  partial class FrmSettings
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
      this.lblOffset = new System.Windows.Forms.Label();
      this.nudOffset = new System.Windows.Forms.NumericUpDown();
      this.btnSave = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      ((System.ComponentModel.ISupportInitialize)(this.nudOffset)).BeginInit();
      this.SuspendLayout();
      // 
      // lblOffset
      // 
      this.lblOffset.AutoSize = true;
      this.lblOffset.Location = new System.Drawing.Point(12, 14);
      this.lblOffset.Name = "lblOffset";
      this.lblOffset.Size = new System.Drawing.Size(114, 13);
      this.lblOffset.TabIndex = 0;
      this.lblOffset.Text = "Offest (in milliseconds):";
      // 
      // nudOffset
      // 
      this.nudOffset.Location = new System.Drawing.Point(132, 12);
      this.nudOffset.Name = "nudOffset";
      this.nudOffset.Size = new System.Drawing.Size(73, 20);
      this.nudOffset.TabIndex = 5;
      // 
      // btnSave
      // 
      this.btnSave.Location = new System.Drawing.Point(30, 38);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new System.Drawing.Size(75, 23);
      this.btnSave.TabIndex = 6;
      this.btnSave.Text = "Save";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(111, 38);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 7;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // FrmSettings
      // 
      this.AcceptButton = this.btnSave;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size(217, 73);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnSave);
      this.Controls.Add(this.nudOffset);
      this.Controls.Add(this.lblOffset);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "FrmSettings";
      this.Text = "Settings";
      ((System.ComponentModel.ISupportInitialize)(this.nudOffset)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion
    private Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog ofdFile = new CommonOpenFileDialog { IsFolderPicker = true };
    private System.Windows.Forms.Label lblOffset;
    private System.Windows.Forms.NumericUpDown nudOffset;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
  }
}

