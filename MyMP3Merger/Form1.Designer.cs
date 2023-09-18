using Microsoft.WindowsAPICodePack.Dialogs;

namespace MyMP3Merger
{
    partial class Form1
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
      this.lblFolder = new System.Windows.Forms.Label();
      this.txtFolder = new System.Windows.Forms.TextBox();
      this.btnOpenFolder = new System.Windows.Forms.Button();
      this.lblArtist = new System.Windows.Forms.Label();
      this.lblAlbum = new System.Windows.Forms.Label();
      this.txtArtist = new System.Windows.Forms.TextBox();
      this.txtAlbum = new System.Windows.Forms.TextBox();
      this.txtLogs = new System.Windows.Forms.TextBox();
      this.btnCancel = new System.Windows.Forms.Button();
      this.btnClear = new System.Windows.Forms.Button();
      this.gbAction = new System.Windows.Forms.GroupBox();
      this.rbRetag = new System.Windows.Forms.RadioButton();
      this.rbTitles = new System.Windows.Forms.RadioButton();
      this.rbMergeSplit = new System.Windows.Forms.RadioButton();
      this.btnGo = new System.Windows.Forms.Button();
      this.gbAction.SuspendLayout();
      this.SuspendLayout();
      // 
      // lblFolder
      // 
      this.lblFolder.AutoSize = true;
      this.lblFolder.Location = new System.Drawing.Point(12, 15);
      this.lblFolder.Name = "lblFolder";
      this.lblFolder.Size = new System.Drawing.Size(39, 13);
      this.lblFolder.TabIndex = 1;
      this.lblFolder.Text = "Folder:";
      // 
      // txtFolder
      // 
      this.txtFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.txtFolder.Location = new System.Drawing.Point(57, 12);
      this.txtFolder.Name = "txtFolder";
      this.txtFolder.Size = new System.Drawing.Size(285, 20);
      this.txtFolder.TabIndex = 2;
      this.txtFolder.Leave += new System.EventHandler(this.txtFolder_Leave);
      // 
      // btnOpenFolder
      // 
      this.btnOpenFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.btnOpenFolder.Location = new System.Drawing.Point(348, 12);
      this.btnOpenFolder.Name = "btnOpenFolder";
      this.btnOpenFolder.Size = new System.Drawing.Size(24, 20);
      this.btnOpenFolder.TabIndex = 3;
      this.btnOpenFolder.Text = "...";
      this.btnOpenFolder.UseVisualStyleBackColor = true;
      this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
      // 
      // lblArtist
      // 
      this.lblArtist.AutoSize = true;
      this.lblArtist.Location = new System.Drawing.Point(12, 42);
      this.lblArtist.Name = "lblArtist";
      this.lblArtist.Size = new System.Drawing.Size(33, 13);
      this.lblArtist.TabIndex = 4;
      this.lblArtist.Text = "Artist:";
      // 
      // lblAlbum
      // 
      this.lblAlbum.AutoSize = true;
      this.lblAlbum.Location = new System.Drawing.Point(12, 69);
      this.lblAlbum.Name = "lblAlbum";
      this.lblAlbum.Size = new System.Drawing.Size(39, 13);
      this.lblAlbum.TabIndex = 5;
      this.lblAlbum.Text = "Album:";
      // 
      // txtArtist
      // 
      this.txtArtist.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.txtArtist.Location = new System.Drawing.Point(57, 39);
      this.txtArtist.Name = "txtArtist";
      this.txtArtist.Size = new System.Drawing.Size(285, 20);
      this.txtArtist.TabIndex = 6;
      // 
      // txtAlbum
      // 
      this.txtAlbum.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.txtAlbum.Location = new System.Drawing.Point(57, 66);
      this.txtAlbum.Name = "txtAlbum";
      this.txtAlbum.Size = new System.Drawing.Size(285, 20);
      this.txtAlbum.TabIndex = 7;
      // 
      // txtLogs
      // 
      this.txtLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.txtLogs.Location = new System.Drawing.Point(15, 160);
      this.txtLogs.Multiline = true;
      this.txtLogs.Name = "txtLogs";
      this.txtLogs.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.txtLogs.Size = new System.Drawing.Size(357, 200);
      this.txtLogs.TabIndex = 8;
      // 
      // btnCancel
      // 
      this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top;
      this.btnCancel.Enabled = false;
      this.btnCancel.Location = new System.Drawing.Point(237, 131);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 9;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // btnClear
      // 
      this.btnClear.Anchor = System.Windows.Forms.AnchorStyles.Top;
      this.btnClear.Location = new System.Drawing.Point(156, 131);
      this.btnClear.Name = "btnClear";
      this.btnClear.Size = new System.Drawing.Size(75, 23);
      this.btnClear.TabIndex = 10;
      this.btnClear.Text = "Clear";
      this.btnClear.UseVisualStyleBackColor = true;
      this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
      // 
      // gbAction
      // 
      this.gbAction.Anchor = System.Windows.Forms.AnchorStyles.Top;
      this.gbAction.Controls.Add(this.rbRetag);
      this.gbAction.Controls.Add(this.rbTitles);
      this.gbAction.Controls.Add(this.rbMergeSplit);
      this.gbAction.Location = new System.Drawing.Point(66, 92);
      this.gbAction.Name = "gbAction";
      this.gbAction.Size = new System.Drawing.Size(255, 33);
      this.gbAction.TabIndex = 15;
      this.gbAction.TabStop = false;
      // 
      // rbRetag
      // 
      this.rbRetag.AutoSize = true;
      this.rbRetag.Location = new System.Drawing.Point(168, 10);
      this.rbRetag.Name = "rbRetag";
      this.rbRetag.Size = new System.Drawing.Size(81, 17);
      this.rbRetag.TabIndex = 2;
      this.rbRetag.Text = "Re-tag Files";
      this.rbRetag.UseVisualStyleBackColor = true;
      // 
      // rbTitles
      // 
      this.rbTitles.AutoSize = true;
      this.rbTitles.Location = new System.Drawing.Point(92, 10);
      this.rbTitles.Name = "rbTitles";
      this.rbTitles.Size = new System.Drawing.Size(70, 17);
      this.rbTitles.TabIndex = 1;
      this.rbTitles.Text = "Get Titles";
      this.rbTitles.UseVisualStyleBackColor = true;
      this.rbTitles.CheckedChanged += new System.EventHandler(this.rbTitles_CheckedChanged);
      // 
      // rbMergeSplit
      // 
      this.rbMergeSplit.AutoSize = true;
      this.rbMergeSplit.Checked = true;
      this.rbMergeSplit.Location = new System.Drawing.Point(6, 10);
      this.rbMergeSplit.Name = "rbMergeSplit";
      this.rbMergeSplit.Size = new System.Drawing.Size(80, 17);
      this.rbMergeSplit.TabIndex = 0;
      this.rbMergeSplit.TabStop = true;
      this.rbMergeSplit.Text = "Merge/Split";
      this.rbMergeSplit.UseVisualStyleBackColor = true;
      // 
      // btnGo
      // 
      this.btnGo.Anchor = System.Windows.Forms.AnchorStyles.Top;
      this.btnGo.Location = new System.Drawing.Point(75, 131);
      this.btnGo.Name = "btnGo";
      this.btnGo.Size = new System.Drawing.Size(75, 23);
      this.btnGo.TabIndex = 16;
      this.btnGo.Text = "Go";
      this.btnGo.UseVisualStyleBackColor = true;
      this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
      // 
      // Form1
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(384, 372);
      this.Controls.Add(this.btnGo);
      this.Controls.Add(this.gbAction);
      this.Controls.Add(this.btnClear);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.txtAlbum);
      this.Controls.Add(this.txtArtist);
      this.Controls.Add(this.lblAlbum);
      this.Controls.Add(this.lblArtist);
      this.Controls.Add(this.btnOpenFolder);
      this.Controls.Add(this.txtFolder);
      this.Controls.Add(this.lblFolder);
      this.Controls.Add(this.txtLogs);
      this.MinimumSize = new System.Drawing.Size(270, 270);
      this.Name = "Form1";
      this.Text = "MP3 Merger";
      this.gbAction.ResumeLayout(false);
      this.gbAction.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnOpenFolder;
        private Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog ofdFile = new CommonOpenFileDialog { IsFolderPicker = true };
        private System.Windows.Forms.Label lblArtist;
        private System.Windows.Forms.Label lblAlbum;
        private System.Windows.Forms.TextBox txtArtist;
        private System.Windows.Forms.TextBox txtAlbum;
        private System.Windows.Forms.TextBox txtLogs;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.GroupBox gbAction;
    private System.Windows.Forms.RadioButton rbRetag;
    private System.Windows.Forms.RadioButton rbTitles;
    private System.Windows.Forms.RadioButton rbMergeSplit;
    private System.Windows.Forms.Button btnGo;
  }
}

