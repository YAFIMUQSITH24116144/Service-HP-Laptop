namespace Service_HP_Laptop.View
{
    partial class Login_pelanggan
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
            this.txtUSNLP = new System.Windows.Forms.TextBox();
            this.txtpwLP = new System.Windows.Forms.TextBox();
            this.BtnMasukLP = new System.Windows.Forms.Button();
            this.BtndaftarLP = new System.Windows.Forms.Button();
            this.lblLP1 = new System.Windows.Forms.Label();
            this.lblLP4 = new System.Windows.Forms.Label();
            this.lblLP2 = new System.Windows.Forms.Label();
            this.lblLP3 = new System.Windows.Forms.Label();
            this.lblLP6 = new System.Windows.Forms.Label();
            this.lblLP5 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.pnlLP = new System.Windows.Forms.Panel();
            this.pnlLP.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtUSNLP
            // 
            this.txtUSNLP.Location = new System.Drawing.Point(158, 47);
            this.txtUSNLP.Name = "txtUSNLP";
            this.txtUSNLP.Size = new System.Drawing.Size(226, 22);
            this.txtUSNLP.TabIndex = 3;
            // 
            // txtpwLP
            // 
            this.txtpwLP.Location = new System.Drawing.Point(158, 83);
            this.txtpwLP.Name = "txtpwLP";
            this.txtpwLP.Size = new System.Drawing.Size(226, 22);
            this.txtpwLP.TabIndex = 4;
            // 
            // BtnMasukLP
            // 
            this.BtnMasukLP.Location = new System.Drawing.Point(287, 142);
            this.BtnMasukLP.Name = "BtnMasukLP";
            this.BtnMasukLP.Size = new System.Drawing.Size(86, 25);
            this.BtnMasukLP.TabIndex = 7;
            this.BtnMasukLP.Text = "Masuk";
            this.BtnMasukLP.UseVisualStyleBackColor = true;
            this.BtnMasukLP.Click += new System.EventHandler(this.button1_Click);
            // 
            // BtndaftarLP
            // 
            this.BtndaftarLP.Location = new System.Drawing.Point(287, 261);
            this.BtndaftarLP.Name = "BtndaftarLP";
            this.BtndaftarLP.Size = new System.Drawing.Size(86, 25);
            this.BtndaftarLP.TabIndex = 8;
            this.BtndaftarLP.Text = "Daftar";
            this.BtndaftarLP.UseVisualStyleBackColor = true;
            // 
            // lblLP1
            // 
            this.lblLP1.AutoSize = true;
            this.lblLP1.Location = new System.Drawing.Point(697, 29);
            this.lblLP1.Name = "lblLP1";
            this.lblLP1.Size = new System.Drawing.Size(47, 16);
            this.lblLP1.TabIndex = 9;
            this.lblLP1.Text = "Masuk";
            // 
            // lblLP4
            // 
            this.lblLP4.AutoSize = true;
            this.lblLP4.Location = new System.Drawing.Point(267, 201);
            this.lblLP4.Name = "lblLP4";
            this.lblLP4.Size = new System.Drawing.Size(129, 16);
            this.lblLP4.TabIndex = 10;
            this.lblLP4.Text = "Belum Punya Akun?!";
            this.lblLP4.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblLP2
            // 
            this.lblLP2.AutoSize = true;
            this.lblLP2.Location = new System.Drawing.Point(14, 53);
            this.lblLP2.Name = "lblLP2";
            this.lblLP2.Size = new System.Drawing.Size(76, 16);
            this.lblLP2.TabIndex = 11;
            this.lblLP2.Text = "User Name";
            // 
            // lblLP3
            // 
            this.lblLP3.AutoSize = true;
            this.lblLP3.Location = new System.Drawing.Point(14, 89);
            this.lblLP3.Name = "lblLP3";
            this.lblLP3.Size = new System.Drawing.Size(67, 16);
            this.lblLP3.TabIndex = 12;
            this.lblLP3.Text = "Password";
            // 
            // lblLP6
            // 
            this.lblLP6.AutoSize = true;
            this.lblLP6.Location = new System.Drawing.Point(110, 89);
            this.lblLP6.Name = "lblLP6";
            this.lblLP6.Size = new System.Drawing.Size(10, 16);
            this.lblLP6.TabIndex = 13;
            this.lblLP6.Text = ":";
            // 
            // lblLP5
            // 
            this.lblLP5.AutoSize = true;
            this.lblLP5.Location = new System.Drawing.Point(110, 53);
            this.lblLP5.Name = "lblLP5";
            this.lblLP5.Size = new System.Drawing.Size(10, 16);
            this.lblLP5.TabIndex = 14;
            this.lblLP5.Text = ":";
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            // 
            // pnlLP
            // 
            this.pnlLP.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.pnlLP.Controls.Add(this.lblLP5);
            this.pnlLP.Controls.Add(this.lblLP6);
            this.pnlLP.Controls.Add(this.lblLP3);
            this.pnlLP.Controls.Add(this.lblLP2);
            this.pnlLP.Controls.Add(this.lblLP4);
            this.pnlLP.Controls.Add(this.BtndaftarLP);
            this.pnlLP.Controls.Add(this.BtnMasukLP);
            this.pnlLP.Controls.Add(this.txtpwLP);
            this.pnlLP.Controls.Add(this.txtUSNLP);
            this.pnlLP.Location = new System.Drawing.Point(46, 73);
            this.pnlLP.Name = "pnlLP";
            this.pnlLP.Size = new System.Drawing.Size(697, 330);
            this.pnlLP.TabIndex = 15;
            // 
            // Login_pelanggan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlLP);
            this.Controls.Add(this.lblLP1);
            this.Name = "Login_pelanggan";
            this.Text = "Login_pelanggan";
            this.Load += new System.EventHandler(this.Login_pelanggan_Load);
            this.pnlLP.ResumeLayout(false);
            this.pnlLP.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtpwLP;
        private System.Windows.Forms.TextBox txtUSNLP;
        private System.Windows.Forms.Button BtnMasukLP;
        private System.Windows.Forms.Button BtndaftarLP;
        private System.Windows.Forms.Label lblLP1;
        private System.Windows.Forms.Label lblLP4;
        private System.Windows.Forms.Label lblLP2;
        private System.Windows.Forms.Label lblLP3;
        private System.Windows.Forms.Label lblLP6;
        private System.Windows.Forms.Label lblLP5;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Panel pnlLP;
    }
}