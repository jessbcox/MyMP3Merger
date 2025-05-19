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
      this.txtAlbum = new System.Windows.Forms.TextBox();
      this.txtArtist = new System.Windows.Forms.TextBox();
      this.lblAlbum = new System.Windows.Forms.Label();
      this.lblArtist = new System.Windows.Forms.Label();
      this.chkDiscEnd = new System.Windows.Forms.CheckBox();
      ((System.ComponentModel.ISupportInitialize)(this.nudOffset)).BeginInit();
      this.SuspendLayout();
      // 
      // lblOffset
      // 
      this.lblOffset.AutoSize = true;
      this.lblOffset.Location = new System.Drawing.Point(12, 67);
      this.lblOffset.Name = "lblOffset";
      this.lblOffset.Size = new System.Drawing.Size(114, 13);
      this.lblOffset.TabIndex = 0;
      this.lblOffset.Text = "Offest (in milliseconds):";
      // 
      // nudOffset
      // 
      this.nudOffset.Location = new System.Drawing.Point(132, 65);
      this.nudOffset.Name = "nudOffset";
      this.nudOffset.Size = new System.Drawing.Size(125, 20);
      this.nudOffset.TabIndex = 3;
      // 
      // btnSave
      // 
      this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
      this.btnSave.Location = new System.Drawing.Point(58, 114);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new System.Drawing.Size(75, 23);
      this.btnSave.TabIndex = 4;
      this.btnSave.Text = "Save";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
      // 
      // btnCancel
      // 
      this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(139, 114);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 5;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // txtAlbum
      // 
      this.txtAlbum.Location = new System.Drawing.Point(57, 39);
      this.txtAlbum.Name = "txtAlbum";
      this.txtAlbum.Size = new System.Drawing.Size(200, 20);
      this.txtAlbum.TabIndex = 2;
      // 
      // txtArtist
      // 
      this.txtArtist.Location = new System.Drawing.Point(57, 12);
      this.txtArtist.Name = "txtArtist";
      this.txtArtist.Size = new System.Drawing.Size(200, 20);
      this.txtArtist.TabIndex = 1;
      // 
      // lblAlbum
      // 
      this.lblAlbum.AutoSize = true;
      this.lblAlbum.Location = new System.Drawing.Point(12, 42);
      this.lblAlbum.Name = "lblAlbum";
      this.lblAlbum.Size = new System.Drawing.Size(39, 13);
      this.lblAlbum.TabIndex = 0;
      this.lblAlbum.Text = "Album:";
      // 
      // lblArtist
      // 
      this.lblArtist.AutoSize = true;
      this.lblArtist.Location = new System.Drawing.Point(12, 15);
      this.lblArtist.Name = "lblArtist";
      this.lblArtist.Size = new System.Drawing.Size(33, 13);
      this.lblArtist.TabIndex = 0;
      this.lblArtist.Text = "Artist:";
      // 
      // chkDiscEnd
      // 
      this.chkDiscEnd.AutoSize = true;
      this.chkDiscEnd.Location = new System.Drawing.Point(15, 91);
      this.chkDiscEnd.Name = "chkDiscEnd";
      this.chkDiscEnd.Size = new System.Drawing.Size(124, 17);
      this.chkDiscEnd.TabIndex = 6;
      this.chkDiscEnd.Text = "\"End/Start of Disc\"?";
      this.chkDiscEnd.UseVisualStyleBackColor = true;
      // 
      // FrmSettings
      // 
      this.AcceptButton = this.btnSave;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size(269, 149);
      this.Controls.Add(this.chkDiscEnd);
      this.Controls.Add(this.txtAlbum);
      this.Controls.Add(this.txtArtist);
      this.Controls.Add(this.lblAlbum);
      this.Controls.Add(this.lblArtist);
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
    private System.Windows.Forms.TextBox txtAlbum;
    private System.Windows.Forms.TextBox txtArtist;
    private System.Windows.Forms.Label lblAlbum;
    private System.Windows.Forms.Label lblArtist;
    private System.Windows.Forms.CheckBox chkDiscEnd;
  }
}

