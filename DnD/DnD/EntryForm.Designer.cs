namespace DnD
{
    partial class EntryForm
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
            this.txtName = new System.Windows.Forms.TextBox();
            this.cbxSchool = new System.Windows.Forms.ComboBox();
            this.cbxLevel = new System.Windows.Forms.ComboBox();
            this.txtCastTime = new System.Windows.Forms.TextBox();
            this.txtRange = new System.Windows.Forms.TextBox();
            this.clbComponents = new System.Windows.Forms.CheckedListBox();
            this.chkRitual = new System.Windows.Forms.CheckBox();
            this.txtMaterials = new System.Windows.Forms.TextBox();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.chkConcentration = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(12, 12);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(219, 20);
            this.txtName.TabIndex = 8;
            this.txtName.Text = "Name";
            // 
            // cbxSchool
            // 
            this.cbxSchool.FormattingEnabled = true;
            this.cbxSchool.Items.AddRange(new object[] {
            "Abjuration",
            "Conjuration",
            "Divination",
            "Enchantment",
            "Evocation",
            "Illusion",
            "Necromancy",
            "Transmutation"});
            this.cbxSchool.Location = new System.Drawing.Point(81, 38);
            this.cbxSchool.Name = "cbxSchool";
            this.cbxSchool.Size = new System.Drawing.Size(91, 21);
            this.cbxSchool.TabIndex = 9;
            this.cbxSchool.Text = "School";
            // 
            // cbxLevel
            // 
            this.cbxLevel.FormattingEnabled = true;
            this.cbxLevel.Items.AddRange(new object[] {
            "Cantrip",
            "First",
            "Second",
            "Third",
            "Fourth",
            "Fifth",
            "Sixth",
            "Seventh",
            "Eighth",
            "Ninth"});
            this.cbxLevel.Location = new System.Drawing.Point(12, 38);
            this.cbxLevel.Name = "cbxLevel";
            this.cbxLevel.Size = new System.Drawing.Size(63, 21);
            this.cbxLevel.TabIndex = 10;
            this.cbxLevel.Text = "Level";
            // 
            // txtCastTime
            // 
            this.txtCastTime.Location = new System.Drawing.Point(12, 65);
            this.txtCastTime.Name = "txtCastTime";
            this.txtCastTime.Size = new System.Drawing.Size(219, 20);
            this.txtCastTime.TabIndex = 11;
            this.txtCastTime.Text = "Casting Time";
            // 
            // txtRange
            // 
            this.txtRange.Location = new System.Drawing.Point(12, 91);
            this.txtRange.Name = "txtRange";
            this.txtRange.Size = new System.Drawing.Size(219, 20);
            this.txtRange.TabIndex = 12;
            this.txtRange.Text = "Range";
            // 
            // clbComponents
            // 
            this.clbComponents.FormattingEnabled = true;
            this.clbComponents.Items.AddRange(new object[] {
            "Verbal",
            "Somatic",
            "Material"});
            this.clbComponents.Location = new System.Drawing.Point(12, 117);
            this.clbComponents.Name = "clbComponents";
            this.clbComponents.Size = new System.Drawing.Size(63, 49);
            this.clbComponents.TabIndex = 13;
            // 
            // chkRitual
            // 
            this.chkRitual.AutoSize = true;
            this.chkRitual.Location = new System.Drawing.Point(178, 40);
            this.chkRitual.Name = "chkRitual";
            this.chkRitual.Size = new System.Drawing.Size(53, 17);
            this.chkRitual.TabIndex = 14;
            this.chkRitual.Text = "Ritual";
            this.chkRitual.UseVisualStyleBackColor = true;
            // 
            // txtMaterials
            // 
            this.txtMaterials.Location = new System.Drawing.Point(81, 117);
            this.txtMaterials.Multiline = true;
            this.txtMaterials.Name = "txtMaterials";
            this.txtMaterials.Size = new System.Drawing.Size(150, 49);
            this.txtMaterials.TabIndex = 15;
            this.txtMaterials.Text = "Materials";
            // 
            // txtDuration
            // 
            this.txtDuration.Location = new System.Drawing.Point(12, 172);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(121, 20);
            this.txtDuration.TabIndex = 16;
            this.txtDuration.Text = "Duration";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(12, 198);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(219, 180);
            this.txtDescription.TabIndex = 18;
            this.txtDescription.Text = "Description";
            // 
            // chkConcentration
            // 
            this.chkConcentration.AutoSize = true;
            this.chkConcentration.Location = new System.Drawing.Point(139, 174);
            this.chkConcentration.Name = "chkConcentration";
            this.chkConcentration.Size = new System.Drawing.Size(92, 17);
            this.chkConcentration.TabIndex = 19;
            this.chkConcentration.Text = "Concentration";
            this.chkConcentration.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 384);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(219, 23);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // EntryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(243, 419);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.chkConcentration);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.txtDuration);
            this.Controls.Add(this.txtMaterials);
            this.Controls.Add(this.chkRitual);
            this.Controls.Add(this.clbComponents);
            this.Controls.Add(this.txtRange);
            this.Controls.Add(this.txtCastTime);
            this.Controls.Add(this.cbxLevel);
            this.Controls.Add(this.cbxSchool);
            this.Controls.Add(this.txtName);
            this.Name = "EntryForm";
            this.Text = "EntryForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cbxSchool;
        private System.Windows.Forms.ComboBox cbxLevel;
        private System.Windows.Forms.TextBox txtCastTime;
        private System.Windows.Forms.TextBox txtRange;
        private System.Windows.Forms.CheckedListBox clbComponents;
        private System.Windows.Forms.CheckBox chkRitual;
        private System.Windows.Forms.TextBox txtMaterials;
        private System.Windows.Forms.TextBox txtDuration;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.CheckBox chkConcentration;
        private System.Windows.Forms.Button btnSave;
    }
}

