using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("FormLoad: Form đã được khởi tạo, kèm theo các control", "FromLoad", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblLoad.ForeColor = Color.Blue;
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            lblActivated.Text = "Activated: Form đang đang được focus";
            lblActivated.ForeColor = Color.Blue;
            lblDeactivate.Text = "Deactivate";
            lblDeactivate.ForeColor = Color.Black;
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            MessageBox.Show("FormShown: Event Shown được gọi khi form hiển thị lần đầu tiên, dùng để khởi tạo các file, kết nối mạng, ...", "FormShown", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblShown.ForeColor = Color.Blue;
        }

        private void Form1_Deactivate(object sender, EventArgs e)
        {
            lblDeactivate.Text = "Deactivate: Form mất focus";
            lblDeactivate.ForeColor = Color.Blue;
            lblActivated.Text = "Activated";
            lblActivated.ForeColor = Color.Black;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show("FormClosing: Form chuẩn bị đóng (đã được yêu cầu đóng bởi người dùng)", "FormClosing", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblFormClosing.ForeColor = Color.Blue;
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            MessageBox.Show("FormClosed: Form đã đóng", "FormClosed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
