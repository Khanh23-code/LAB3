using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai7
{
    public partial class frmTicketBox : Form
    {
        private int[,] seats;       // lưu trạng thái ghế với 0, 1, 2 là <trống>, <đang chọn>, <đã chọn> (trắng, xanh, vàng)

        public frmTicketBox()
        {
            InitializeComponent();

            seats = new int[3, 5];  // Tất cả giá trị = 0
            // Một số ghế đã chọn sẵn
            seats[0, 1] = 2;
            seats[1, 1] = 2;
            seats[1, 3] = 2;
            seats[2, 0] = 2;

            DrawSeatBox();
        }

        #region Initial Functions

        private void DrawSeatBox()
        {
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    if (seats[r, c] == 2)
                    {
                        string lName = SeatIDtoLabel(r, c);
                        Label label = FindLabelWithName(lName);
                        if (label != null)
                        {
                            label.BackColor = Color.Yellow;
                            label.Cursor = Cursors.Default;
                        }
                    }
                }
            }
        }

        private Label FindLabelWithName(string name)
        {
            Control[] controls = Controls.Find(name, true);

            if (controls.Length > 0)
            {
                Label label = controls[0] as Label;
                return label;
            }

            return null;
        }

        #endregion
        


        #region Support Functions

        private int GetPrice(int row)
        {
            switch (row)
            {
                case 0: return 5000;
                case 1: return 6500;
                case 2: return 8000;
            }
            return 0;
        }

        private string SeatIDtoLabel(int row, int col)
        {
            char c = 'C';
            if (row == 0)
            {
                c = 'A';
            }
            if (row == 1)
            {
                c = 'B';
            }

            return "lbl" + c.ToString() + (col + 1);
        }

        #endregion



        #region Events / Main Logic

        // Thoát
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        #region Select cho từng vị trí
        private void label_Click(object sender, EventArgs e)
        {
            Label label = sender as Label;
            if (label != null) HandleSelect(label);
        }

        private void HandleSelect(Label label)        // Trả về false nếu đang Select (màu xanh)
        {
            // lName có dạng lbl*_ với * là A/B/C, _ là 1-5

            string lName = label.Name;

            int row = 2, col = int.Parse(lName[4].ToString()) - 1;
            switch (lName[3])
            {
                case 'A': row = 0; break;
                case 'B': row = 1; break;
            }

            if (seats[row, col] == 0)       // Chưa chọn
            {
                seats[row, col] = 1;
                label.BackColor = Color.DeepSkyBlue;
            }
            else if (seats[row, col] == 1)  // Đang chọn
            {
                seats[row, col] = 0;
                label.BackColor = SystemColors.Control;
            }
            else                           // Đã xác nhận
            {
                MessageBox.Show("Vị trí này đã được bán!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand);
            }
        }
        #endregion

        #region Logic chọn (btnSelect)
        private void btnSelect_Click(object sender, EventArgs e)
        {
            int price = ConfirmSelect();
            lblShowPrice.Text = price.ToString("N0") + " VND";

            MessageBox.Show("Xác nhận đặt vé thành công! Vui lòng thanh toán!", "Xác nhận", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
        }

        private int ConfirmSelect()
        {
            int price = 0;

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    if (seats[r, c] == 1)
                    {
                        string lName = SeatIDtoLabel(r, c);
                        Label label = FindLabelWithName(lName);

                        if (label != null)
                        {
                            seats[r, c] = 2;
                            label.BackColor = Color.Yellow;
                            label.Cursor = Cursors.Default;
                            price += GetPrice(r);
                        }
                    }
                }
            }

            return price;
        }
        #endregion

        #region Logic hủy bỏ (btnCacel)
        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelSelect();
            lblShowPrice.Text = "0 VND";
        }

        private void CancelSelect()
        {
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    if (seats[r, c] == 1)
                    {
                        string lName = SeatIDtoLabel(r, c);
                        Label label = FindLabelWithName(lName);

                        if (label != null)
                        {
                            seats[r, c] = 1;
                            label.BackColor = SystemColors.Control;
                        }
                    }
                }
            }
        }
        #endregion


        #endregion
    }
}
