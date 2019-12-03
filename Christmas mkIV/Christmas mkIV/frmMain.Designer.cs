partial class frmMain
{
    #region Designer Generated Code

    private void InitializeComponent()
    {
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnRemove = new System.Windows.Forms.Button();
        this.btnShuffle = new System.Windows.Forms.Button();
        this.btnClear = new System.Windows.Forms.Button();
        this.btnExit = new System.Windows.Forms.Button();
        this.lstList = new System.Windows.Forms.ListBox();
        this.btnDisplay = new System.Windows.Forms.Button();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnLoad = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblName
        // 
        this.lblName.AutoSize = true;
        this.lblName.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.lblName.Location = new System.Drawing.Point(12, 9);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(116, 23);
        this.lblName.TabIndex = 0;
        this.lblName.Text = "Enter a name:";
        // 
        // txtName
        // 
        this.txtName.Location = new System.Drawing.Point(134, 12);
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(138, 20);
        this.txtName.TabIndex = 1;
        // 
        // btnAdd
        // 
        this.btnAdd.Location = new System.Drawing.Point(12, 49);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(75, 23);
        this.btnAdd.TabIndex = 2;
        this.btnAdd.Text = "Add";
        this.btnAdd.UseVisualStyleBackColor = true;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
        // 
        // btnRemove
        // 
        this.btnRemove.Location = new System.Drawing.Point(12, 77);
        this.btnRemove.Name = "btnRemove";
        this.btnRemove.Size = new System.Drawing.Size(75, 23);
        this.btnRemove.TabIndex = 3;
        this.btnRemove.Text = "Remove";
        this.btnRemove.UseVisualStyleBackColor = true;
        this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
        // 
        // btnShuffle
        // 
        this.btnShuffle.Location = new System.Drawing.Point(12, 133);
        this.btnShuffle.Name = "btnShuffle";
        this.btnShuffle.Size = new System.Drawing.Size(75, 23);
        this.btnShuffle.TabIndex = 4;
        this.btnShuffle.Text = "Shuffle";
        this.btnShuffle.UseVisualStyleBackColor = true;
        this.btnShuffle.Click += new System.EventHandler(this.btnShuffle_Click);
        // 
        // btnClear
        // 
        this.btnClear.Location = new System.Drawing.Point(12, 161);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(75, 23);
        this.btnClear.TabIndex = 5;
        this.btnClear.Text = "Clear";
        this.btnClear.UseVisualStyleBackColor = true;
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        // 
        // btnExit
        // 
        this.btnExit.Location = new System.Drawing.Point(12, 245);
        this.btnExit.Name = "btnExit";
        this.btnExit.Size = new System.Drawing.Size(75, 23);
        this.btnExit.TabIndex = 6;
        this.btnExit.Text = "Exit";
        this.btnExit.UseVisualStyleBackColor = true;
        this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
        // 
        // lstList
        // 
        this.lstList.FormattingEnabled = true;
        this.lstList.Location = new System.Drawing.Point(102, 52);
        this.lstList.Name = "lstList";
        this.lstList.Size = new System.Drawing.Size(170, 212);
        this.lstList.TabIndex = 7;
        // 
        // btnDisplay
        // 
        this.btnDisplay.Location = new System.Drawing.Point(12, 105);
        this.btnDisplay.Name = "btnDisplay";
        this.btnDisplay.Size = new System.Drawing.Size(75, 23);
        this.btnDisplay.TabIndex = 8;
        this.btnDisplay.Text = "Display List";
        this.btnDisplay.UseVisualStyleBackColor = true;
        this.btnDisplay.Click += new System.EventHandler(this.btnDisplay_Click);
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(12, 217);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(75, 23);
        this.btnSave.TabIndex = 9;
        this.btnSave.Text = "Save";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        // 
        // btnLoad
        // 
        this.btnLoad.Location = new System.Drawing.Point(12, 189);
        this.btnLoad.Name = "btnLoad";
        this.btnLoad.Size = new System.Drawing.Size(75, 23);
        this.btnLoad.TabIndex = 10;
        this.btnLoad.Text = "Load";
        this.btnLoad.UseVisualStyleBackColor = true;
        this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
        // 
        // frmMain
        // 
        this.AcceptButton = this.btnAdd;
        this.ClientSize = new System.Drawing.Size(284, 278);
        this.Controls.Add(this.btnLoad);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnDisplay);
        this.Controls.Add(this.lstList);
        this.Controls.Add(this.btnExit);
        this.Controls.Add(this.btnClear);
        this.Controls.Add(this.btnShuffle);
        this.Controls.Add(this.btnRemove);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.txtName);
        this.Controls.Add(this.lblName);
        this.Name = "frmMain";
        this.Text = "Christmas mkIV";
        this.ResumeLayout(false);
        this.PerformLayout();

    }
    #endregion

    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnRemove;
    private System.Windows.Forms.Button btnShuffle;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Button btnExit;
    private System.Windows.Forms.ListBox lstList;
    private System.Windows.Forms.Button btnDisplay;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnLoad;

}