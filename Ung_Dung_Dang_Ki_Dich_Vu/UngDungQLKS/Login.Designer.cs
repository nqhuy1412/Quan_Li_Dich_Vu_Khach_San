namespace UngDungQLKS
{
    partial class Login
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
            this.txt_Tk = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_Mk = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_DN = new System.Windows.Forms.Button();
            this.btn_Dk = new System.Windows.Forms.Button();
            this.btn_Thoat = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.cmb_MaCV = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 123);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên tài khoản";
            // 
            // txt_Tk
            // 
            this.txt_Tk.Location = new System.Drawing.Point(145, 120);
            this.txt_Tk.Name = "txt_Tk";
            this.txt_Tk.Size = new System.Drawing.Size(216, 22);
            this.txt_Tk.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(51, 177);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Mật khẩu";
            // 
            // txt_Mk
            // 
            this.txt_Mk.Location = new System.Drawing.Point(145, 177);
            this.txt_Mk.Name = "txt_Mk";
            this.txt_Mk.Size = new System.Drawing.Size(216, 22);
            this.txt_Mk.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(91, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(291, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "THÔNG TIN ĐĂNG NHẬP";
            // 
            // btn_DN
            // 
            this.btn_DN.Location = new System.Drawing.Point(145, 242);
            this.btn_DN.Name = "btn_DN";
            this.btn_DN.Size = new System.Drawing.Size(100, 23);
            this.btn_DN.TabIndex = 5;
            this.btn_DN.Text = "Đăng nhập";
            this.btn_DN.UseVisualStyleBackColor = true;
            this.btn_DN.Click += new System.EventHandler(this.btn_DN_Click);
            // 
            // btn_Dk
            // 
            this.btn_Dk.Location = new System.Drawing.Point(267, 242);
            this.btn_Dk.Name = "btn_Dk";
            this.btn_Dk.Size = new System.Drawing.Size(75, 23);
            this.btn_Dk.TabIndex = 6;
            this.btn_Dk.Text = "Đăng kí";
            this.btn_Dk.UseVisualStyleBackColor = true;
            this.btn_Dk.Click += new System.EventHandler(this.btn_Dk_Click);
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.Location = new System.Drawing.Point(367, 242);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(75, 23);
            this.btn_Thoat.TabIndex = 7;
            this.btn_Thoat.Text = "Thoát";
            this.btn_Thoat.UseVisualStyleBackColor = true;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(51, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Tên chức vụ";
            // 
            // cmb_MaCV
            // 
            this.cmb_MaCV.FormattingEnabled = true;
            this.cmb_MaCV.Location = new System.Drawing.Point(145, 70);
            this.cmb_MaCV.Name = "cmb_MaCV";
            this.cmb_MaCV.Size = new System.Drawing.Size(216, 24);
            this.cmb_MaCV.TabIndex = 9;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(532, 323);
            this.Controls.Add(this.cmb_MaCV);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.btn_Dk);
            this.Controls.Add(this.btn_DN);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_Mk);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_Tk);
            this.Controls.Add(this.label1);
            this.Name = "Login";
            this.Text = "Đăng nhập";
            this.Load += new System.EventHandler(this.Login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_Tk;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_Mk;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_DN;
        private System.Windows.Forms.Button btn_Dk;
        private System.Windows.Forms.Button btn_Thoat;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_MaCV;
    }
}