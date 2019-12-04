namespace NameShuffle
{
    partial class FrmExclusions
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
            this.lblExclusionsFor = new System.Windows.Forms.Label();
            this.lstNames = new System.Windows.Forms.ListBox();
            this.lstExclusions = new System.Windows.Forms.ListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblExclusionsFor
            // 
            this.lblExclusionsFor.AutoSize = true;
            this.lblExclusionsFor.Font = new System.Drawing.Font("Arial Black", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExclusionsFor.Location = new System.Drawing.Point(45, 9);
            this.lblExclusionsFor.Name = "lblExclusionsFor";
            this.lblExclusionsFor.Size = new System.Drawing.Size(185, 31);
            this.lblExclusionsFor.TabIndex = 0;
            this.lblExclusionsFor.Text = "Exclusions for";
            // 
            // lstNames
            // 
            this.lstNames.FormattingEnabled = true;
            this.lstNames.Location = new System.Drawing.Point(11, 73);
            this.lstNames.Margin = new System.Windows.Forms.Padding(2);
            this.lstNames.Name = "lstNames";
            this.lstNames.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstNames.Size = new System.Drawing.Size(111, 173);
            this.lstNames.Sorted = true;
            this.lstNames.TabIndex = 1;
            // 
            // lstExclusions
            // 
            this.lstExclusions.FormattingEnabled = true;
            this.lstExclusions.Location = new System.Drawing.Point(152, 73);
            this.lstExclusions.Margin = new System.Windows.Forms.Padding(2);
            this.lstExclusions.Name = "lstExclusions";
            this.lstExclusions.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstExclusions.Size = new System.Drawing.Size(111, 173);
            this.lstExclusions.Sorted = true;
            this.lstExclusions.TabIndex = 18;
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnAdd.Image = global::NameShuffle.Properties.Resources.plus;
            this.btnAdd.Location = new System.Drawing.Point(126, 135);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(22, 22);
            this.btnAdd.TabIndex = 19;
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAddName_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemove.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnRemove.Image = global::NameShuffle.Properties.Resources.plus;
            this.btnRemove.Location = new System.Drawing.Point(126, 161);
            this.btnRemove.Margin = new System.Windows.Forms.Padding(2);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(22, 22);
            this.btnRemove.TabIndex = 20;
            this.btnRemove.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // lblName
            // 
            this.lblName.Font = new System.Drawing.Font("Arial Black", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(12, 40);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(250, 31);
            this.lblName.TabIndex = 21;
            this.lblName.Text = "Name";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(18, 104);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(42, 25);
            this.btnClose.TabIndex = 24;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FrmExclusions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(274, 257);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lstExclusions);
            this.Controls.Add(this.lstNames);
            this.Controls.Add(this.lblExclusionsFor);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmExclusions";
            this.Text = "Exclusions";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblExclusionsFor;
        private System.Windows.Forms.ListBox lstNames;
        private System.Windows.Forms.ListBox lstExclusions;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnClose;
    }
}