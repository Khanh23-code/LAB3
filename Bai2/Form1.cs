using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Bai2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Random rand = new Random();

            Graphics g = e.Graphics;

            int x = rand.Next(0, Size.Width);
            int y = rand.Next(0, Size.Height);

            Color randomColor = Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(255));
            Brush brush = new SolidBrush(randomColor);

            g.DrawString("Paint Event", new Font("Times New Roman", 20), brush, x, y);

            brush.Dispose();
        }
    }
}