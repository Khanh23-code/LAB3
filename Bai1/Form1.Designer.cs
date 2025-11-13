namespace Bai1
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblLoad = new System.Windows.Forms.Label();
            this.lblActivated = new System.Windows.Forms.Label();
            this.lblShown = new System.Windows.Forms.Label();
            this.lblFormClosing = new System.Windows.Forms.Label();
            this.lblFormClosed = new System.Windows.Forms.Label();
            this.lblDeactivate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(195, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(369, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "MINH HỌA VÒNG ĐỜI CỦA FORM";
            // 
            // lblLoad
            // 
            this.lblLoad.AutoSize = true;
            this.lblLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoad.Location = new System.Drawing.Point(348, 117);
            this.lblLoad.Name = "lblLoad";
            this.lblLoad.Size = new System.Drawing.Size(38, 16);
            this.lblLoad.TabIndex = 1;
            this.lblLoad.Text = "Load";
            // 
            // lblActivated
            // 
            this.lblActivated.AutoSize = true;
            this.lblActivated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActivated.Location = new System.Drawing.Point(337, 158);
            this.lblActivated.Name = "lblActivated";
            this.lblActivated.Size = new System.Drawing.Size(63, 16);
            this.lblActivated.TabIndex = 1;
            this.lblActivated.Text = "Activated";
            // 
            // lblShown
            // 
            this.lblShown.AutoSize = true;
            this.lblShown.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShown.Location = new System.Drawing.Point(343, 199);
            this.lblShown.Name = "lblShown";
            this.lblShown.Size = new System.Drawing.Size(47, 16);
            this.lblShown.TabIndex = 1;
            this.lblShown.Text = "Shown";
            // 
            // lblFormClosing
            // 
            this.lblFormClosing.AutoSize = true;
            this.lblFormClosing.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormClosing.Location = new System.Drawing.Point(331, 240);
            this.lblFormClosing.Name = "lblFormClosing";
            this.lblFormClosing.Size = new System.Drawing.Size(83, 16);
            this.lblFormClosing.TabIndex = 1;
            this.lblFormClosing.Text = "FormClosing";
            // 
            // lblFormClosed
            // 
            this.lblFormClosed.AutoSize = true;
            this.lblFormClosed.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormClosed.Location = new System.Drawing.Point(332, 281);
            this.lblFormClosed.Name = "lblFormClosed";
            this.lblFormClosed.Size = new System.Drawing.Size(81, 16);
            this.lblFormClosed.TabIndex = 1;
            this.lblFormClosed.Text = "FormClosed";
            // 
            // lblDeactivate
            // 
            this.lblDeactivate.AutoSize = true;
            this.lblDeactivate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeactivate.Location = new System.Drawing.Point(334, 322);
            this.lblDeactivate.Name = "lblDeactivate";
            this.lblDeactivate.Size = new System.Drawing.Size(72, 16);
            this.lblDeactivate.TabIndex = 1;
            this.lblDeactivate.Text = "Deactivate";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblDeactivate);
            this.Controls.Add(this.lblFormClosed);
            this.Controls.Add(this.lblFormClosing);
            this.Controls.Add(this.lblShown);
            this.Controls.Add(this.lblActivated);
            this.Controls.Add(this.lblLoad);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Activated += new System.EventHandler(this.Form1_Activated);
            this.Deactivate += new System.EventHandler(this.Form1_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblLoad;
        private System.Windows.Forms.Label lblActivated;
        private System.Windows.Forms.Label lblShown;
        private System.Windows.Forms.Label lblFormClosing;
        private System.Windows.Forms.Label lblFormClosed;
        private System.Windows.Forms.Label lblDeactivate;
    }
}

