using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Bai9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void chkMale_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMale.Checked )
            {
                chkFemale.Checked = false;
            }
        }

        private void chkFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFemale.Checked )
            {
                chkMale.Checked = false;
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(lstAvaiSubs);

            for (int i = 0; i < lstAvaiSubs.Items.Count; i++)
            {
                var item = lstAvaiSubs.Items[i];

                if (selectedItems.Contains(item))
                {
                    lstSelectedSubs.Items.Add(item);
                    lstAvaiSubs.Items.Remove(item);
                    i--;
                }
            }
        }

        private void btnUnselect_Click(object sender, EventArgs e)
        {
            ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(lstSelectedSubs);

            for (int i = 0; i < lstSelectedSubs.Items.Count; i++)
            {
                var item = lstSelectedSubs.Items[i];

                if (selectedItems.Contains(item))
                {
                    lstAvaiSubs.Items.Add(item);
                    lstSelectedSubs.Items.Remove(item);
                    i--;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "" || txtName.Text == "" || cmbMajor.SelectedItem == null || (!chkMale.Checked && !chkFemale.Checked) || lstSelectedSubs.Items.Count <= 0)
            {
                MessageBox.Show("Xin vui lòng nhập đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Kiểm tra trùng
            for (int i = 0; i < dgvMain.Rows.Count; i++)
            {
                if (dgvMain.Rows[i].Cells[0].Value == null) break;

                if (txtID.Text == dgvMain.Rows[i].Cells[0].Value.ToString())
                {
                    MessageBox.Show("Thông tin của sinh viên này đã được lưu trước đó!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information );
                    return;
                }
            }

            string sex = chkMale.Checked ? "Nam" : "Nữ";
            dgvMain.Rows.Add(txtID.Text, txtName.Text, cmbMajor.Text, sex, lstSelectedSubs.Items.Count);

            txtID.Text = "";
            txtName.Text = "";
            cmbMajor.SelectedItem = null;
            chkMale.Checked = chkFemale.Checked = false;
            ResetListView();
        }

        private void ResetListView()
        {
            lstAvaiSubs.Items.Clear();
            lstSelectedSubs.Items.Clear();

            lstAvaiSubs.Items.Add("Cơ sở dữ liệu");
            lstAvaiSubs.Items.Add("Lập trình trực quan");
            lstAvaiSubs.Items.Add("Hệ điều hành");
            lstAvaiSubs.Items.Add("Nhập môn mạng máy tính");
            lstAvaiSubs.Items.Add("Nhập môn lập trình");
            lstAvaiSubs.Items.Add("Tổ chức và cấu trúc máy tính II");
            lstAvaiSubs.Items.Add("Đại số tuyến tính");
            lstAvaiSubs.Items.Add("Lập trình hướng đối tượng");
            lstAvaiSubs.Items.Add("Cấu trúc dữ liệu - giải thuật");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMain.SelectedRows.Count <= 0) return;


            DataGridViewRow row = dgvMain.SelectedRows[0];

            DialogResult res = MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {row.Cells[0].Value.ToString()}", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res == DialogResult.Yes)
            {
                dgvMain.Rows.Remove(row);
            }
        }
    }
}
