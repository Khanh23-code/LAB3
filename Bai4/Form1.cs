using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Graphics g = this.CreateGraphics();
                
                Rectangle rec = new Rectangle(0, 0, Width, Height);

                SolidBrush brush = new SolidBrush(colorDialog1.Color);

                g.FillRectangle(brush, rec);
            }
        }
    }
}
