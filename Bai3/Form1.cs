using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3
{
    public partial class Form1 : Form
    {
        private Random random = new Random();   // Tạo đối tượng Random để lấy mã màu ngẫu nhiên

        public Form1()
        {
            InitializeComponent();
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            this.BackColor = System.Drawing.Color.FromArgb(255, random.Next(0, 256), random.Next(0, 256), random.Next(0, 256));
        }
    }
}
