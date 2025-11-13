using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ShowR()
        {
            lblR.Visible = true;
            lblRAns.Visible = true;
        }

        private void HideR()
        {
            lblR.Visible = false;
            lblRAns.Visible = false;
        }

        private void txtNum1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)       // Nếu không phải là Digit hoặc dấu backspace
            {
                e.Handled = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtNum1.Text == "" || txtNum2.Text == "") return;

            long Num1 = long.Parse(txtNum1.Text);
            long Num2 = long.Parse(txtNum2.Text);
            long Ans = Num1 + Num2;

            txtAns.Text = Ans + "";

            HideR();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            if (txtNum1.Text == "" || txtNum2.Text == "") return;

            long Num1 = long.Parse(txtNum1.Text);
            long Num2 = long.Parse(txtNum2.Text);
            long Ans = Num1 - Num2;

            txtAns.Text = Ans + "";

            HideR();
        }

        private void btnDup_Click(object sender, EventArgs e)
        {
            if (txtNum1.Text == "" || txtNum2.Text == "") return;

            long Num1 = long.Parse(txtNum1.Text);
            long Num2 = long.Parse(txtNum2.Text);
            long Ans = Num1 * Num2;

            txtAns.Text = Ans + "";

            HideR();
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            if (txtNum1.Text == "" || txtNum2.Text == "") return;

            long Num1 = long.Parse(txtNum1.Text);
            long Num2 = long.Parse(txtNum2.Text);

            if (Num2 == 0)
            {
                MessageBox.Show("Lỗi chia cho 0!", "Lỗi", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);   
                return;
            }

            long Ans = Num1 / Num2;
            long R = Num1 % Num2;

            txtAns.Text = Ans + "";

            if (R != 0)
            {
                lblRAns.Text = R + "";
                ShowR();
            }
        }
    }
}
