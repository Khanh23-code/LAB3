namespace Bai9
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
            this.grbInfo = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUnselect = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.lstSelectedSubs = new System.Windows.Forms.ListBox();
            this.lstAvaiSubs = new System.Windows.Forms.ListBox();
            this.chkFemale = new System.Windows.Forms.CheckBox();
            this.chkMale = new System.Windows.Forms.CheckBox();
            this.cmbMajor = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblSubjects = new System.Windows.Forms.Label();
            this.lblSex = new System.Windows.Forms.Label();
            this.lblMajor = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.dgvMain = new System.Windows.Forms.DataGridView();
            this.clmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmMajor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmSex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmSubsAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grbInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.SuspendLayout();
            // 
            // grbInfo
            // 
            this.grbInfo.Controls.Add(this.btnDelete);
            this.grbInfo.Controls.Add(this.btnSave);
            this.grbInfo.Controls.Add(this.btnUnselect);
            this.grbInfo.Controls.Add(this.btnSelect);
            this.grbInfo.Controls.Add(this.lstSelectedSubs);
            this.grbInfo.Controls.Add(this.lstAvaiSubs);
            this.grbInfo.Controls.Add(this.chkFemale);
            this.grbInfo.Controls.Add(this.chkMale);
            this.grbInfo.Controls.Add(this.cmbMajor);
            this.grbInfo.Controls.Add(this.txtName);
            this.grbInfo.Controls.Add(this.txtID);
            this.grbInfo.Controls.Add(this.lblSubjects);
            this.grbInfo.Controls.Add(this.lblSex);
            this.grbInfo.Controls.Add(this.lblMajor);
            this.grbInfo.Controls.Add(this.lblName);
            this.grbInfo.Controls.Add(this.lblID);
            this.grbInfo.Location = new System.Drawing.Point(13, 12);
            this.grbInfo.Name = "grbInfo";
            this.grbInfo.Size = new System.Drawing.Size(782, 247);
            this.grbInfo.TabIndex = 0;
            this.grbInfo.TabStop = false;
            this.grbInfo.Text = "Thông tin sinh viên";
            // 
            // btnDelete
            // 
            this.btnDelete.AutoSize = true;
            this.btnDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnDelete.Location = new System.Drawing.Point(407, 208);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(64, 23);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Xóa Chọn";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.AutoSize = true;
            this.btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnSave.Location = new System.Drawing.Point(308, 208);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(87, 23);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Lưu Thông Tin";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUnselect
            // 
            this.btnUnselect.AutoSize = true;
            this.btnUnselect.Location = new System.Drawing.Point(388, 175);
            this.btnUnselect.Name = "btnUnselect";
            this.btnUnselect.Size = new System.Drawing.Size(44, 27);
            this.btnUnselect.TabIndex = 7;
            this.btnUnselect.Text = "<";
            this.btnUnselect.UseVisualStyleBackColor = true;
            this.btnUnselect.Click += new System.EventHandler(this.btnUnselect_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(388, 146);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(44, 27);
            this.btnSelect.TabIndex = 6;
            this.btnSelect.Text = ">";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // lstSelectedSubs
            // 
            this.lstSelectedSubs.FormattingEnabled = true;
            this.lstSelectedSubs.Location = new System.Drawing.Point(452, 146);
            this.lstSelectedSubs.Name = "lstSelectedSubs";
            this.lstSelectedSubs.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lstSelectedSubs.Size = new System.Drawing.Size(198, 56);
            this.lstSelectedSubs.TabIndex = 0;
            // 
            // lstAvaiSubs
            // 
            this.lstAvaiSubs.FormattingEnabled = true;
            this.lstAvaiSubs.Items.AddRange(new object[] {
            "Cơ sở dữ liệu",
            "Lập trình trực quan",
            "Hệ điều hành",
            "Nhập môn mạng máy tính",
            "Nhập môn lập trình",
            "Tổ chức và cấu trúc máy tính II",
            "Đại số tuyến tính",
            "Lập trình hướng đối tượng",
            "Cấu trúc dữ liệu - giải thuật"});
            this.lstAvaiSubs.Location = new System.Drawing.Point(170, 146);
            this.lstAvaiSubs.Name = "lstAvaiSubs";
            this.lstAvaiSubs.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lstAvaiSubs.Size = new System.Drawing.Size(198, 56);
            this.lstAvaiSubs.TabIndex = 0;
            // 
            // chkFemale
            // 
            this.chkFemale.AutoSize = true;
            this.chkFemale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkFemale.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkFemale.Location = new System.Drawing.Point(375, 93);
            this.chkFemale.Name = "chkFemale";
            this.chkFemale.Size = new System.Drawing.Size(37, 17);
            this.chkFemale.TabIndex = 5;
            this.chkFemale.Text = "Nữ";
            this.chkFemale.UseVisualStyleBackColor = true;
            this.chkFemale.CheckedChanged += new System.EventHandler(this.chkFemale_CheckedChanged);
            // 
            // chkMale
            // 
            this.chkMale.AutoSize = true;
            this.chkMale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkMale.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkMale.Location = new System.Drawing.Point(308, 93);
            this.chkMale.Name = "chkMale";
            this.chkMale.Size = new System.Drawing.Size(45, 17);
            this.chkMale.TabIndex = 4;
            this.chkMale.Text = "Nam";
            this.chkMale.UseVisualStyleBackColor = true;
            this.chkMale.CheckedChanged += new System.EventHandler(this.chkMale_CheckedChanged);
            // 
            // cmbMajor
            // 
            this.cmbMajor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMajor.FormattingEnabled = true;
            this.cmbMajor.Items.AddRange(new object[] {
            "Kỹ thuật phần mềm",
            "Hệ thống thông tin",
            "Kỹ thuật máy tính",
            "Khoa học máy tính",
            "Công nghệ thông tin",
            "Thương mại điện tử",
            "Chương trình tiên tiến",
            "Khác..."});
            this.cmbMajor.Location = new System.Drawing.Point(308, 65);
            this.cmbMajor.Name = "cmbMajor";
            this.cmbMajor.Size = new System.Drawing.Size(249, 21);
            this.cmbMajor.TabIndex = 3;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(308, 39);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(249, 20);
            this.txtName.TabIndex = 2;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(308, 13);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(249, 20);
            this.txtID.TabIndex = 1;
            // 
            // lblSubjects
            // 
            this.lblSubjects.AutoSize = true;
            this.lblSubjects.Location = new System.Drawing.Point(167, 120);
            this.lblSubjects.Name = "lblSubjects";
            this.lblSubjects.Size = new System.Drawing.Size(113, 13);
            this.lblSubjects.TabIndex = 0;
            this.lblSubjects.Text = "Các môn học tham gia";
            // 
            // lblSex
            // 
            this.lblSex.AutoSize = true;
            this.lblSex.Location = new System.Drawing.Point(167, 94);
            this.lblSex.Name = "lblSex";
            this.lblSex.Size = new System.Drawing.Size(51, 13);
            this.lblSex.TabIndex = 0;
            this.lblSex.Text = "Giới Tính";
            // 
            // lblMajor
            // 
            this.lblMajor.AutoSize = true;
            this.lblMajor.Location = new System.Drawing.Point(167, 68);
            this.lblMajor.Name = "lblMajor";
            this.lblMajor.Size = new System.Drawing.Size(62, 13);
            this.lblMajor.TabIndex = 0;
            this.lblMajor.Text = "Ngành Học";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(167, 42);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(43, 13);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Họ Tên";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(167, 16);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(70, 13);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "Mã Sinh Viên";
            // 
            // dgvMain
            // 
            this.dgvMain.AllowUserToAddRows = false;
            this.dgvMain.AllowUserToDeleteRows = false;
            this.dgvMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmID,
            this.clmName,
            this.clmMajor,
            this.clmSex,
            this.clmSubsAmount});
            this.dgvMain.Location = new System.Drawing.Point(12, 265);
            this.dgvMain.MultiSelect = false;
            this.dgvMain.Name = "dgvMain";
            this.dgvMain.ReadOnly = true;
            this.dgvMain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMain.Size = new System.Drawing.Size(783, 172);
            this.dgvMain.TabIndex = 0;
            // 
            // clmID
            // 
            this.clmID.HeaderText = "MSSV";
            this.clmID.Name = "clmID";
            this.clmID.ReadOnly = true;
            this.clmID.Width = 125;
            // 
            // clmName
            // 
            this.clmName.HeaderText = "Họ Tên";
            this.clmName.Name = "clmName";
            this.clmName.ReadOnly = true;
            this.clmName.Width = 225;
            // 
            // clmMajor
            // 
            this.clmMajor.HeaderText = "Chuyên Ngành";
            this.clmMajor.Name = "clmMajor";
            this.clmMajor.ReadOnly = true;
            this.clmMajor.Width = 225;
            // 
            // clmSex
            // 
            this.clmSex.HeaderText = "Giới Tính";
            this.clmSex.Name = "clmSex";
            this.clmSex.ReadOnly = true;
            // 
            // clmSubsAmount
            // 
            this.clmSubsAmount.HeaderText = "Số Môn";
            this.clmSubsAmount.Name = "clmSubsAmount";
            this.clmSubsAmount.ReadOnly = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvMain);
            this.Controls.Add(this.grbInfo);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.grbInfo.ResumeLayout(false);
            this.grbInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbInfo;
        private System.Windows.Forms.DataGridView dgvMain;
        private System.Windows.Forms.Label lblSubjects;
        private System.Windows.Forms.Label lblSex;
        private System.Windows.Forms.Label lblMajor;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.ComboBox cmbMajor;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.ListBox lstSelectedSubs;
        private System.Windows.Forms.ListBox lstAvaiSubs;
        private System.Windows.Forms.CheckBox chkFemale;
        private System.Windows.Forms.CheckBox chkMale;
        private System.Windows.Forms.Button btnUnselect;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmName;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmMajor;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSex;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSubsAmount;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
    }
}

