using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            UpdateSumMoney();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Kiểm tra đầy đủ thông tin
            if (txtAccNum.Text == "" || txtUserName.Text == "" || txtUserAdress.Text == "" || txtAccMoney.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            // Kiểm tra dữ liệu đã có chưa
            string acc = txtAccNum.Text;
            int accIndex = -1;

            foreach(ListViewItem item in lvMain.Items)
            {
                if (item.SubItems[1].Text == acc)
                {
                    accIndex = item.Index;
                    break;
                }
            }

            // TH1: Thêm dữ liệu
            if (accIndex == -1)
            {
                string[] subitems = new string[] { (lvMain.Items.Count + 1) + "", txtAccNum.Text, txtUserName.Text, txtUserAdress.Text, txtAccMoney.Text };
                ListViewItem item = new ListViewItem(subitems);

                lvMain.Items.Add(item);

                // Cập nhật tổng tiền
                UpdateSumMoney();

                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.None);
            }

            // TH2: Cập nhật dữ liệu
            else
            {
                ListViewItem item = lvMain.Items[accIndex];

                item.SubItems[2].Text = txtUserName.Text;
                item.SubItems[3].Text = txtUserAdress.Text;
                item.SubItems[4].Text = txtAccMoney.Text;

                // Cập nhật tổng tiền
                UpdateSumMoney();

                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.None);
            }
        }

        private void UpdateSumMoney()
        {
            long sumMoney = 0;
            foreach (ListViewItem item in lvMain.Items)
            {
                long money = long.Parse(item.SubItems[4].Text);
                sumMoney += money;
            }
            lblShowSum.Text = sumMoney.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string acc = txtAccNum.Text;
            int accIndex = -1;

            foreach (ListViewItem item in lvMain.Items)
            {
                if (item.SubItems[1].Text == acc)
                {
                    accIndex = item.Index;
                    break;
                }
            }


            // TH1: Có dữ liệu xóa
            if (accIndex != -1)
            {
                DialogResult res = MessageBox.Show($"Bạn chắc chắn muốn xóa tài khoản {txtAccNum.Text} chứ?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.No) return;

                lvMain.Items.RemoveAt(accIndex);

                // Cập nhật lại STT
                int index = 1;
                foreach (ListViewItem item in lvMain.Items)
                {
                    item.SubItems[0].Text = index + "";
                    index++;
                }

                // Cập nhật tổng tiền
                UpdateSumMoney();

                MessageBox.Show("Xóa tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.None);
            }

            // TH2: Không có dữ liệu xóa
            else
            {
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtAccNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtAccMoney_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void lvMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvMain.SelectedItems.Count > 0)
            {
                ListViewItem item = lvMain.SelectedItems[0];

                txtAccNum.Text = item.SubItems[1].Text;
                txtUserName.Text = item.SubItems[2].Text;
                txtUserAdress.Text = item.SubItems[3].Text;
                txtAccMoney.Text = item.SubItems[4].Text;
            }
        }
    }
}
