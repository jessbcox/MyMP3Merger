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
      this.lblMergeOrSplit = new System.Windows.Forms.Label();
      this.gbMergeOrSplit = new System.Windows.Forms.GroupBox();
      this.rbSplit = new System.Windows.Forms.RadioButton();
      this.rbMerge = new System.Windows.Forms.RadioButton();
      this.lblOffset = new System.Windows.Forms.Label();
      this.nudOffset = new System.Windows.Forms.NumericUpDown();
      this.btnSave = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.gbMergeOrSplit.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.nudOffset)).BeginInit();
      this.SuspendLayout();
      // 
      // lblMergeOrSplit
      // 
      this.lblMergeOrSplit.AutoSize = true;
      this.lblMergeOrSplit.Location = new System.Drawing.Point(12, 24);
      this.lblMergeOrSplit.Name = "lblMergeOrSplit";
      this.lblMergeOrSplit.Size = new System.Drawing.Size(75, 13);
      this.lblMergeOrSplit.TabIndex = 0;
      this.lblMergeOrSplit.Text = "Merge or Split:";
      // 
      // gbMergeOrSplit
      // 
      this.gbMergeOrSplit.Controls.Add(this.rbSplit);
      this.gbMergeOrSplit.Controls.Add(this.rbMerge);
      this.gbMergeOrSplit.Location = new System.Drawing.Point(93, 12);
      this.gbMergeOrSplit.Name = "gbMergeOrSplit";
      this.gbMergeOrSplit.Size = new System.Drawing.Size(118, 32);
      this.gbMergeOrSplit.TabIndex = 1;
      this.gbMergeOrSplit.TabStop = false;
      // 
      // rbSplit
      // 
      this.rbSplit.AutoSize = true;
      this.rbSplit.Location = new System.Drawing.Point(67, 10);
      this.rbSplit.Name = "rbSplit";
      this.rbSplit.Size = new System.Drawing.Size(45, 17);
      this.rbSplit.TabIndex = 2;
      this.rbSplit.Text = "Split";
      this.rbSplit.UseVisualStyleBackColor = true;
      // 
      // rbMerge
      // 
      this.rbMerge.AutoSize = true;
      this.rbMerge.Checked = true;
      this.rbMerge.Location = new System.Drawing.Point(6, 10);
      this.rbMerge.Name = "rbMerge";
      this.rbMerge.Size = new System.Drawing.Size(55, 17);
      this.rbMerge.TabIndex = 1;
      this.rbMerge.TabStop = true;
      this.rbMerge.Text = "Merge";
      this.rbMerge.UseVisualStyleBackColor = true;
      // 
      // lblOffset
      // 
      this.lblOffset.AutoSize = true;
      this.lblOffset.Location = new System.Drawing.Point(12, 52);
      this.lblOffset.Name = "lblOffset";
      this.lblOffset.Size = new System.Drawing.Size(114, 13);
      this.lblOffset.TabIndex = 0;
      this.lblOffset.Text = "Offest (in milliseconds):";
      // 
      // nudOffset
      // 
      this.nudOffset.Location = new System.Drawing.Point(132, 50);
      this.nudOffset.Name = "nudOffset";
      this.nudOffset.Size = new System.Drawing.Size(73, 20);
      this.nudOffset.TabIndex = 5;
      // 
      // btnSave
      // 
      this.btnSave.Location = new System.Drawing.Point(40, 76);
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
      this.btnCancel.Location = new System.Drawing.Point(121, 76);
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
      this.ClientSize = new System.Drawing.Size(237, 111);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnSave);
      this.Controls.Add(this.nudOffset);
      this.Controls.Add(this.lblOffset);
      this.Controls.Add(this.gbMergeOrSplit);
      this.Controls.Add(this.lblMergeOrSplit);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "FrmSettings";
      this.Text = "Settings";
      this.gbMergeOrSplit.ResumeLayout(false);
      this.gbMergeOrSplit.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.nudOffset)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion
    private Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog ofdFile = new CommonOpenFileDialog { IsFolderPicker = true };
    private System.Windows.Forms.Label lblMergeOrSplit;
    private System.Windows.Forms.GroupBox gbMergeOrSplit;
    private System.Windows.Forms.RadioButton rbSplit;
    private System.Windows.Forms.RadioButton rbMerge;
    private System.Windows.Forms.Label lblOffset;
    private System.Windows.Forms.NumericUpDown nudOffset;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
  }
}

