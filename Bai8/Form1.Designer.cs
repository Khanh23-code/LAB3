namespace Bai8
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
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem(new string[] {
            "1",
            "0790",
            "Nguyễn Đăng Khánh",
            "60 TH",
            "1000000000",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem4 = new System.Windows.Forms.ListViewItem(new string[] {
            "2",
            "2312",
            "Nguyễn Khánh Đăng",
            "126 Đường Số 6",
            "2500000000"}, -1);
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSum = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserAdress = new System.Windows.Forms.Label();
            this.lblAccMoney = new System.Windows.Forms.Label();
            this.txtAccNum = new System.Windows.Forms.TextBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.txtUserAdress = new System.Windows.Forms.TextBox();
            this.txtAccMoney = new System.Windows.Forms.TextBox();
            this.lvMain = new System.Windows.Forms.ListView();
            this.clmSTT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmAccNum = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmUserName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmAdress = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmAccMoney = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblShowSum = new System.Windows.Forms.Label();
            this.lblAccNum = new System.Windows.Forms.Label();
            this.lblVND = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 32.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(800, 77);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ THÔNG TIN TÀI KHOẢN";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSum
            // 
            this.lblSum.AutoSize = true;
            this.lblSum.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSum.Location = new System.Drawing.Point(577, 426);
            this.lblSum.Name = "lblSum";
            this.lblSum.Size = new System.Drawing.Size(66, 16);
            this.lblSum.TabIndex = 0;
            this.lblSum.Text = "Tổng tiền:";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.Location = new System.Drawing.Point(147, 105);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(103, 16);
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "Tên khách hàng";
            // 
            // lblUserAdress
            // 
            this.lblUserAdress.AutoSize = true;
            this.lblUserAdress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserAdress.Location = new System.Drawing.Point(131, 133);
            this.lblUserAdress.Name = "lblUserAdress";
            this.lblUserAdress.Size = new System.Drawing.Size(119, 16);
            this.lblUserAdress.TabIndex = 0;
            this.lblUserAdress.Text = "Địa chỉ khách hàng";
            // 
            // lblAccMoney
            // 
            this.lblAccMoney.AutoSize = true;
            this.lblAccMoney.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccMoney.Location = new System.Drawing.Point(112, 161);
            this.lblAccMoney.Name = "lblAccMoney";
            this.lblAccMoney.Size = new System.Drawing.Size(138, 16);
            this.lblAccMoney.TabIndex = 0;
            this.lblAccMoney.Text = "Số tiền trong tài khoản";
            // 
            // txtAccNum
            // 
            this.txtAccNum.Location = new System.Drawing.Point(274, 76);
            this.txtAccNum.Name = "txtAccNum";
            this.txtAccNum.Size = new System.Drawing.Size(391, 20);
            this.txtAccNum.TabIndex = 1;
            this.txtAccNum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAccNum_KeyPress);
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(274, 104);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(391, 20);
            this.txtUserName.TabIndex = 2;
            // 
            // txtUserAdress
            // 
            this.txtUserAdress.Location = new System.Drawing.Point(274, 132);
            this.txtUserAdress.Name = "txtUserAdress";
            this.txtUserAdress.Size = new System.Drawing.Size(391, 20);
            this.txtUserAdress.TabIndex = 3;
            // 
            // txtAccMoney
            // 
            this.txtAccMoney.Location = new System.Drawing.Point(274, 160);
            this.txtAccMoney.Name = "txtAccMoney";
            this.txtAccMoney.Size = new System.Drawing.Size(391, 20);
            this.txtAccMoney.TabIndex = 4;
            this.txtAccMoney.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAccMoney_KeyPress);
            // 
            // lvMain
            // 
            this.lvMain.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmSTT,
            this.clmAccNum,
            this.clmUserName,
            this.clmAdress,
            this.clmAccMoney});
            this.lvMain.FullRowSelect = true;
            this.lvMain.HideSelection = false;
            this.lvMain.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem3,
            listViewItem4});
            this.lvMain.Location = new System.Drawing.Point(12, 215);
            this.lvMain.Name = "lvMain";
            this.lvMain.Size = new System.Drawing.Size(776, 199);
            this.lvMain.TabIndex = 4;
            this.lvMain.UseCompatibleStateImageBehavior = false;
            this.lvMain.View = System.Windows.Forms.View.Details;
            this.lvMain.SelectedIndexChanged += new System.EventHandler(this.lvMain_SelectedIndexChanged);
            // 
            // clmSTT
            // 
            this.clmSTT.Text = "STT";
            // 
            // clmAccNum
            // 
            this.clmAccNum.Text = "Mã tài khoản";
            this.clmAccNum.Width = 100;
            // 
            // clmUserName
            // 
            this.clmUserName.Text = "Tên khách hàng";
            this.clmUserName.Width = 200;
            // 
            // clmAdress
            // 
            this.clmAdress.Text = "Địa chỉ";
            this.clmAdress.Width = 200;
            // 
            // clmAccMoney
            // 
            this.clmAccMoney.Text = "Số tiền";
            this.clmAccMoney.Width = 200;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(433, 186);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 23);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Thêm / Cập nhật";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(550, 186);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(63, 23);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(630, 186);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(63, 23);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Thoát";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblShowSum
            // 
            this.lblShowSum.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblShowSum.Location = new System.Drawing.Point(649, 427);
            this.lblShowSum.Name = "lblShowSum";
            this.lblShowSum.Size = new System.Drawing.Size(97, 14);
            this.lblShowSum.TabIndex = 9;
            this.lblShowSum.Text = "label1";
            // 
            // lblAccNum
            // 
            this.lblAccNum.AutoSize = true;
            this.lblAccNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccNum.Location = new System.Drawing.Point(147, 77);
            this.lblAccNum.Name = "lblAccNum";
            this.lblAccNum.Size = new System.Drawing.Size(81, 16);
            this.lblAccNum.TabIndex = 0;
            this.lblAccNum.Text = "Số tài khoản";
            // 
            // lblVND
            // 
            this.lblVND.AutoSize = true;
            this.lblVND.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVND.Location = new System.Drawing.Point(752, 426);
            this.lblVND.Name = "lblVND";
            this.lblVND.Size = new System.Drawing.Size(36, 16);
            this.lblVND.TabIndex = 0;
            this.lblVND.Text = "VND";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblShowSum);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.lvMain);
            this.Controls.Add(this.txtAccMoney);
            this.Controls.Add(this.txtUserAdress);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.txtAccNum);
            this.Controls.Add(this.lblAccMoney);
            this.Controls.Add(this.lblUserAdress);
            this.Controls.Add(this.lblAccNum);
            this.Controls.Add(this.lblUserName);
            this.Controls.Add(this.lblVND);
            this.Controls.Add(this.lblSum);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Quản Lý Thông Tin Tài Khoản";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSum;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserAdress;
        private System.Windows.Forms.Label lblAccMoney;
        private System.Windows.Forms.TextBox txtAccNum;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtUserAdress;
        private System.Windows.Forms.TextBox txtAccMoney;
        private System.Windows.Forms.ListView lvMain;
        private System.Windows.Forms.ColumnHeader clmSTT;
        private System.Windows.Forms.ColumnHeader clmUserName;
        private System.Windows.Forms.ColumnHeader clmAdress;
        private System.Windows.Forms.ColumnHeader clmAccMoney;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ColumnHeader clmAccNum;
        private System.Windows.Forms.Label lblShowSum;
        private System.Windows.Forms.Label lblAccNum;
        private System.Windows.Forms.Label lblVND;
    }
}

