using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai6
{
    public partial class frmCalculator : Form
    {
        // Sử dụng kiểu decimal để tránh lỗi làm tròn số
        private decimal currentVal = 0;
        private decimal tempVal = 0;
        private char tempOper = '_';        // Đánh dấu rỗng
        private decimal memoryVal = 0;
        private bool canOverride = false;   // Ghi đè số mới lên kết quả vừa tính toán

        public frmCalculator()
        {
            InitializeComponent();
        }

        #region Support Functions

        private void UpdateCurrentValue()
        {
            currentVal = decimal.Parse(lblScreen.Text);
        }

        private void PrintCurrentValue()
        {
            lblScreen.Text = currentVal.ToString("0.##########");
        }

        private bool CheckValue0()
        {
            return (currentVal == 0 && !lblScreen.Text.Contains("."));
        }

        #endregion

        #region Menustrip
        private void mnuItemEdit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Editing!");
        }

        private void mnuItemView_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Viewing");
        }

        private void mnuItemHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Helping");
        }

        #endregion

        #region 0-9 Buttons

        // Khi nhấn số:
        //      + lblScreen = 0
        //      + lblScreen != 0

        private void btn1_Click(object sender, EventArgs e)
        {
            if (CheckValue0() || canOverride)
            {
                canOverride = false;
                lblScreen.Text = "1";
            }
            else
            {
                lblScreen.Text += "1";
            }

            UpdateCurrentValue();
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (CheckValue0() || canOverride)
            {
                canOverride = false;
                lblScreen.Text = "2";
            }
            else
            {
                lblScreen.Text += "2";
            }

            UpdateCurrentValue();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (CheckValue0() || canOverride)
            {
                canOverride = false;
                lblScreen.Text = "3";
            }
            else
            {
                lblScreen.Text += "3";
            }

            UpdateCurrentValue();
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (CheckValue0() || canOverride)
            {
                canOverride = false;
                lblScreen.Text = "4";
            }
            else
            {
                lblScreen.Text += "4";
            }

            UpdateCurrentValue();
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (CheckValue0() || canOverride)
            {
                canOverride = false;
                lblScreen.Text = "5";
            }
            else
            {
                lblScreen.Text += "5";
            }

            UpdateCurrentValue();
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (CheckValue0() || canOverride)
            {
                canOverride = false;
                lblScreen.Text = "6";
            }
            else
            {
                lblScreen.Text += "6";
            }

            UpdateCurrentValue();
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (CheckValue0() || canOverride)
            {
                canOverride = false;
                lblScreen.Text = "7";
            }
            else
            {
                lblScreen.Text += "7";
            }

            UpdateCurrentValue();
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (CheckValue0() || canOverride)
            {
                canOverride = false;
                lblScreen.Text = "8";
            }
            else
            {
                lblScreen.Text += "8";
            }

            UpdateCurrentValue();
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (CheckValue0() || canOverride)
            {
                canOverride = false;
                lblScreen.Text = "9";
            }
            else
            {
                lblScreen.Text += "9";
            }

            UpdateCurrentValue();
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            if (CheckValue0() || canOverride)
            {
                canOverride = false;
                lblScreen.Text = "0";
            }
            else
            {
                lblScreen.Text += "0";
            }

            UpdateCurrentValue();
        }


        #endregion

        #region Operation Buttons

        private void btnEqual_Click(object sender, EventArgs e)
        {
            // Dấu "=": In trên lblTempMemory: tempVal + tempOper + currentVal + "=" 
            //      + Khi có phép tính (lblTempMemory.Text != "")
            //      + Khi ko có

            if (tempOper == '_')
            {
                lblTempMemory.Text = currentVal.ToString("0.##########") + " =";
                canOverride = true;
            }
            else        
            {
                // B4
                if (tempOper == '/' && currentVal == 0)
                {
                    lblTempMemory.Text = "";
                    lblScreen.Text = "ERROR!!!";
                    tempOper = '_';
                    return;
                }

                lblTempMemory.Text = lblTempMemory.Text = tempVal.ToString("0.##########") + " " + tempOper + " " + currentVal.ToString("0.##########") + " =";

                // B5                
                switch(tempOper)
                {
                    case '+': currentVal = tempVal + currentVal; break;
                    case '-': currentVal = tempVal - currentVal; break;
                    case '*': currentVal = tempVal * currentVal; break;
                    case '/': currentVal = tempVal / currentVal; break;
                }

                canOverride = true;     
                tempOper = '_';
                tempVal = 0;

                PrintCurrentValue();
            }
        }

        // Tính toán (bấm vào button):
        // B1: Gán tempVal = currentVal, tempOper
        // B2: Hiển thị lblTempMemory: tempVal + tempOper
        // B3: Reset currentVal, cho nhập giá trị thứ 2
        // (Bấm "=")
        // B4.0: Check có bị chia 0 nếu là phép / 
        // B4: Hiển thị lblTempMemory: tempVal + tempOper + currentVal + "="
        // B5: Cập nhật currentVal bằng kết quả

        private void btnPlus_Click(object sender, EventArgs e)
        {
            tempVal = currentVal;
            tempOper = '+';

            lblTempMemory.Text = tempVal.ToString("0.##########") + " " + tempOper;

            lblScreen.Text = "0";
            UpdateCurrentValue();
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            tempVal = currentVal;
            tempOper = '-';

            lblTempMemory.Text = tempVal.ToString("0.##########") + " " + tempOper;

            lblScreen.Text = "0";
            UpdateCurrentValue();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tempVal = currentVal;
            tempOper = '*';

            lblTempMemory.Text = tempVal.ToString("0.##########") + " " + tempOper;

            lblScreen.Text = "0";
            UpdateCurrentValue();
        }

        private void btDivide_Click(object sender, EventArgs e)
        {
            tempVal = currentVal;
            tempOper = '/';

            lblTempMemory.Text = tempVal.ToString("0.##########") + " " + tempOper;

            lblScreen.Text = "0";
            UpdateCurrentValue();
        }

        #endregion

        #region Delete Buttons

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            string text = lblScreen.Text;

            if (-10 < currentVal && currentVal < 10 && !text.Contains("."))
            {
                lblScreen.Text = "0";
            }
            else
            {
                string cur = lblScreen.Text;
                lblScreen.Text = cur.Remove(cur.Length - 1, 1);
            }

            UpdateCurrentValue();
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            // Reset all (trừ Memory)
            lblScreen.Text = "0";
            lblTempMemory.Text = "";

            currentVal = 0;
            tempVal = 0;
            tempOper = '_';
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            // Reset currentVal
            lblScreen.Text = "0";
            currentVal = 0;

            if (tempOper == '_')
            {
                lblTempMemory.Text = "";
            }
        }

        #endregion

        #region Math-support Buttons

        private void btnNegate_Click(object sender, EventArgs e)
        {
            if (currentVal == 0) return;

            if (currentVal > 0)
            {
                lblScreen.Text = "-" + lblScreen.Text;
            }
            else
            {
                string text = lblScreen.Text;
                lblScreen.Text = text.Remove(0, 1);
            }

            UpdateCurrentValue();
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            string text = lblScreen.Text;

            if (text.Contains(".")) return;

            lblScreen.Text += ".";

            // Ko cần UpdateCurrentValue thì nếu thêm "." mà ko thêm số khác thì giá trị ko đổi
        }

        private void btnInvecrse_Click(object sender, EventArgs e)
        {
            // Hiển thị
            lblTempMemory.Text = $"1/({lblScreen.Text}) =";

            currentVal = 1 / currentVal;
            PrintCurrentValue();
            canOverride = true;
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            // Hiển thị
            lblTempMemory.Text = $"{lblScreen.Text}% =";

            currentVal = currentVal / 100;
            PrintCurrentValue();
            canOverride = true;
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            // Hiển thị
            lblTempMemory.Text = $"sqrt({lblScreen.Text}) =";

            currentVal = decimal.Parse(Math.Sqrt((double)currentVal) + "");
            PrintCurrentValue();
            canOverride = true;
        }



        #endregion

        #region Memory Buttons

        private void btnMS_Click(object sender, EventArgs e)
        {
            // Memory Store
            memoryVal = currentVal;
            btnMC.Enabled = true;
            btnMR.Enabled = true;
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            // Memory Recall
            currentVal = memoryVal;
            PrintCurrentValue();
        }

        private void btnMC_Click(object sender, EventArgs e)
        {
            // Memory Clear
            memoryVal = 0;
            btnMC.Enabled = false;
            btnMR.Enabled = false;
        }

        private void btnMplus_Click(object sender, EventArgs e)
        {
            // Memory Add
            memoryVal += currentVal;
        }

        #endregion
    }
}