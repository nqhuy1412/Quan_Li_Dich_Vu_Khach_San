namespace UngDungQLKS
{
    partial class Form_QuanTriVien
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
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.tabControlAdmin = new System.Windows.Forms.TabControl();
            this.tabPageHeThong = new System.Windows.Forms.TabPage();
            this.grpRestore = new System.Windows.Forms.GroupBox();
            this.btnThucHienRestore = new System.Windows.Forms.Button();
            this.txtDuongDanRestore = new System.Windows.Forms.TextBox();
            this.btnChonFileRestore = new System.Windows.Forms.Button();
            this.lblRestoreFile = new System.Windows.Forms.Label();
            this.grpBackup = new System.Windows.Forms.GroupBox();
            this.btnThucHienBackup = new System.Windows.Forms.Button();
            this.txtDuongDanBackup = new System.Windows.Forms.TextBox();
            this.btnChonDuongDan = new System.Windows.Forms.Button();
            this.lblBackupPath = new System.Windows.Forms.Label();
            this.tabPageNguoiDung = new System.Windows.Forms.TabPage();
            this.grpTaoUser = new System.Windows.Forms.GroupBox();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnTaoUser = new System.Windows.Forms.Button();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.lblUserName = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtLoginName = new System.Windows.Forms.TextBox();
            this.lblLoginName = new System.Windows.Forms.Label();
            this.tabControlAdmin.SuspendLayout();
            this.tabPageHeThong.SuspendLayout();
            this.grpRestore.SuspendLayout();
            this.grpBackup.SuspendLayout();
            this.tabPageNguoiDung.SuspendLayout();
            this.grpTaoUser.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Location = new System.Drawing.Point(660, 405);
            this.btnDangXuat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(126, 35);
            this.btnDangXuat.TabIndex = 3;
            this.btnDangXuat.Text = "Đăng Xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // tabControlAdmin
            // 
            this.tabControlAdmin.Controls.Add(this.tabPageHeThong);
            this.tabControlAdmin.Controls.Add(this.tabPageNguoiDung);
            this.tabControlAdmin.Location = new System.Drawing.Point(10, 10);
            this.tabControlAdmin.Name = "tabControlAdmin";
            this.tabControlAdmin.SelectedIndex = 0;
            this.tabControlAdmin.Size = new System.Drawing.Size(780, 390);
            this.tabControlAdmin.TabIndex = 2;
            // 
            // tabPageHeThong
            // 
            this.tabPageHeThong.Controls.Add(this.grpRestore);
            this.tabPageHeThong.Controls.Add(this.grpBackup);
            this.tabPageHeThong.Location = new System.Drawing.Point(4, 25);
            this.tabPageHeThong.Name = "tabPageHeThong";
            this.tabPageHeThong.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageHeThong.Size = new System.Drawing.Size(772, 361);
            this.tabPageHeThong.TabIndex = 0;
            this.tabPageHeThong.Text = "Quản lý Hệ thống (Backup/Restore)";
            this.tabPageHeThong.UseVisualStyleBackColor = true;
            // 
            // grpRestore
            // 
            this.grpRestore.Controls.Add(this.btnThucHienRestore);
            this.grpRestore.Controls.Add(this.txtDuongDanRestore);
            this.grpRestore.Controls.Add(this.btnChonFileRestore);
            this.grpRestore.Controls.Add(this.lblRestoreFile);
            this.grpRestore.Location = new System.Drawing.Point(400, 20);
            this.grpRestore.Name = "grpRestore";
            this.grpRestore.Size = new System.Drawing.Size(350, 180);
            this.grpRestore.TabIndex = 1;
            this.grpRestore.TabStop = false;
            this.grpRestore.Text = "Khôi phục CSDL (Restore)";
            // 
            // btnThucHienRestore
            // 
            this.btnThucHienRestore.Location = new System.Drawing.Point(110, 110);
            this.btnThucHienRestore.Name = "btnThucHienRestore";
            this.btnThucHienRestore.Size = new System.Drawing.Size(130, 40);
            this.btnThucHienRestore.TabIndex = 3;
            this.btnThucHienRestore.Text = "Thực hiện Restore";
            this.btnThucHienRestore.UseVisualStyleBackColor = true;
            this.btnThucHienRestore.Click += new System.EventHandler(this.btnThucHienRestore_Click);
            // 
            // txtDuongDanRestore
            // 
            this.txtDuongDanRestore.Location = new System.Drawing.Point(16, 55);
            this.txtDuongDanRestore.Name = "txtDuongDanRestore";
            this.txtDuongDanRestore.ReadOnly = true;
            this.txtDuongDanRestore.Size = new System.Drawing.Size(230, 22);
            this.txtDuongDanRestore.TabIndex = 1;
            // 
            // btnChonFileRestore
            // 
            this.btnChonFileRestore.Location = new System.Drawing.Point(252, 53);
            this.btnChonFileRestore.Name = "btnChonFileRestore";
            this.btnChonFileRestore.Size = new System.Drawing.Size(85, 27);
            this.btnChonFileRestore.TabIndex = 2;
            this.btnChonFileRestore.Text = "Chọn File";
            this.btnChonFileRestore.UseVisualStyleBackColor = true;
            this.btnChonFileRestore.Click += new System.EventHandler(this.btnChonFileRestore_Click);
            // 
            // lblRestoreFile
            // 
            this.lblRestoreFile.AutoSize = true;
            this.lblRestoreFile.Location = new System.Drawing.Point(13, 30);
            this.lblRestoreFile.Name = "lblRestoreFile";
            this.lblRestoreFile.Size = new System.Drawing.Size(124, 16);
            this.lblRestoreFile.TabIndex = 0;
            this.lblRestoreFile.Text = "Đường dẫn file .bak:";
            // 
            // grpBackup
            // 
            this.grpBackup.Controls.Add(this.btnThucHienBackup);
            this.grpBackup.Controls.Add(this.txtDuongDanBackup);
            this.grpBackup.Controls.Add(this.btnChonDuongDan);
            this.grpBackup.Controls.Add(this.lblBackupPath);
            this.grpBackup.Location = new System.Drawing.Point(20, 20);
            this.grpBackup.Name = "grpBackup";
            this.grpBackup.Size = new System.Drawing.Size(350, 180);
            this.grpBackup.TabIndex = 0;
            this.grpBackup.TabStop = false;
            this.grpBackup.Text = "Sao lưu CSDL (Backup)";
            // 
            // btnThucHienBackup
            // 
            this.btnThucHienBackup.Location = new System.Drawing.Point(110, 110);
            this.btnThucHienBackup.Name = "btnThucHienBackup";
            this.btnThucHienBackup.Size = new System.Drawing.Size(130, 40);
            this.btnThucHienBackup.TabIndex = 3;
            this.btnThucHienBackup.Text = "Thực hiện Backup";
            this.btnThucHienBackup.UseVisualStyleBackColor = true;
            this.btnThucHienBackup.Click += new System.EventHandler(this.btnThucHienBackup_Click);
            // 
            // txtDuongDanBackup
            // 
            this.txtDuongDanBackup.Location = new System.Drawing.Point(16, 55);
            this.txtDuongDanBackup.Name = "txtDuongDanBackup";
            this.txtDuongDanBackup.ReadOnly = true;
            this.txtDuongDanBackup.Size = new System.Drawing.Size(230, 22);
            this.txtDuongDanBackup.TabIndex = 1;
            // 
            // btnChonDuongDan
            // 
            this.btnChonDuongDan.Location = new System.Drawing.Point(252, 53);
            this.btnChonDuongDan.Name = "btnChonDuongDan";
            this.btnChonDuongDan.Size = new System.Drawing.Size(85, 27);
            this.btnChonDuongDan.TabIndex = 2;
            this.btnChonDuongDan.Text = "Chọn Folder";
            this.btnChonDuongDan.UseVisualStyleBackColor = true;
            this.btnChonDuongDan.Click += new System.EventHandler(this.btnChonDuongDan_Click);
            // 
            // lblBackupPath
            // 
            this.lblBackupPath.AutoSize = true;
            this.lblBackupPath.Location = new System.Drawing.Point(13, 30);
            this.lblBackupPath.Name = "lblBackupPath";
            this.lblBackupPath.Size = new System.Drawing.Size(136, 16);
            this.lblBackupPath.TabIndex = 0;
            this.lblBackupPath.Text = "Chọn nơi lưu trữ (.bak):";
            // 
            // tabPageNguoiDung
            // 
            this.tabPageNguoiDung.Controls.Add(this.grpTaoUser);
            this.tabPageNguoiDung.Location = new System.Drawing.Point(4, 25);
            this.tabPageNguoiDung.Name = "tabPageNguoiDung";
            this.tabPageNguoiDung.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageNguoiDung.Size = new System.Drawing.Size(772, 361);
            this.tabPageNguoiDung.TabIndex = 1;
            this.tabPageNguoiDung.Text = "Quản lý Người dùng (User/Role)";
            this.tabPageNguoiDung.UseVisualStyleBackColor = true;
            // 
            // grpTaoUser
            // 
            this.grpTaoUser.Controls.Add(this.cboRole);
            this.grpTaoUser.Controls.Add(this.lblRole);
            this.grpTaoUser.Controls.Add(this.btnTaoUser);
            this.grpTaoUser.Controls.Add(this.txtUserName);
            this.grpTaoUser.Controls.Add(this.lblUserName);
            this.grpTaoUser.Controls.Add(this.txtPassword);
            this.grpTaoUser.Controls.Add(this.lblPassword);
            this.grpTaoUser.Controls.Add(this.txtLoginName);
            this.grpTaoUser.Controls.Add(this.lblLoginName);
            this.grpTaoUser.Location = new System.Drawing.Point(20, 20);
            this.grpTaoUser.Name = "grpTaoUser";
            this.grpTaoUser.Size = new System.Drawing.Size(370, 300);
            this.grpTaoUser.TabIndex = 0;
            this.grpTaoUser.TabStop = false;
            this.grpTaoUser.Text = "Tạo Tài khoản & Phân quyền";
            // 
            // cboRole
            // 
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.FormattingEnabled = true;
            this.cboRole.Location = new System.Drawing.Point(130, 165);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new System.Drawing.Size(200, 24);
            this.cboRole.TabIndex = 8;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(20, 170);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(121, 16);
            this.lblRole.TabIndex = 7;
            this.lblRole.Text = "Phân quyền (Role):";
            // 
            // btnTaoUser
            // 
            this.btnTaoUser.Location = new System.Drawing.Point(130, 220);
            this.btnTaoUser.Name = "btnTaoUser";
            this.btnTaoUser.Size = new System.Drawing.Size(130, 40);
            this.btnTaoUser.TabIndex = 9;
            this.btnTaoUser.Text = "Tạo Tài khoản";
            this.btnTaoUser.UseVisualStyleBackColor = true;
            this.btnTaoUser.Click += new System.EventHandler(this.btnTaoUser_Click);
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(130, 125);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(200, 22);
            this.txtUserName.TabIndex = 5;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(20, 130);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(96, 16);
            this.lblUserName.TabIndex = 4;
            this.lblUserName.Text = "Tên User (DB):";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(130, 85);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(200, 22);
            this.txtPassword.TabIndex = 3;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 90);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(64, 16);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "Mật khẩu:";
            // 
            // txtLoginName
            // 
            this.txtLoginName.Location = new System.Drawing.Point(130, 45);
            this.txtLoginName.Name = "txtLoginName";
            this.txtLoginName.Size = new System.Drawing.Size(200, 22);
            this.txtLoginName.TabIndex = 1;
            // 
            // lblLoginName
            // 
            this.lblLoginName.AutoSize = true;
            this.lblLoginName.Location = new System.Drawing.Point(20, 50);
            this.lblLoginName.Name = "lblLoginName";
            this.lblLoginName.Size = new System.Drawing.Size(107, 16);
            this.lblLoginName.TabIndex = 0;
            this.lblLoginName.Text = "Tên Login (SQL):";
            // 
            // Form_QuanTriVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDangXuat);
            this.Controls.Add(this.tabControlAdmin);
            this.Name = "Form_QuanTriVien";
            this.Text = "Form_Admin";
            this.Load += new System.EventHandler(this.Form_QuanTriVien_Load);
            this.tabControlAdmin.ResumeLayout(false);
            this.tabPageHeThong.ResumeLayout(false);
            this.grpRestore.ResumeLayout(false);
            this.grpRestore.PerformLayout();
            this.grpBackup.ResumeLayout(false);
            this.grpBackup.PerformLayout();
            this.tabPageNguoiDung.ResumeLayout(false);
            this.grpTaoUser.ResumeLayout(false);
            this.grpTaoUser.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.TabControl tabControlAdmin;
        private System.Windows.Forms.TabPage tabPageHeThong;
        private System.Windows.Forms.GroupBox grpRestore;
        private System.Windows.Forms.Button btnThucHienRestore;
        private System.Windows.Forms.TextBox txtDuongDanRestore;
        private System.Windows.Forms.Button btnChonFileRestore;
        private System.Windows.Forms.Label lblRestoreFile;
        private System.Windows.Forms.GroupBox grpBackup;
        private System.Windows.Forms.Button btnThucHienBackup;
        private System.Windows.Forms.TextBox txtDuongDanBackup;
        private System.Windows.Forms.Button btnChonDuongDan;
        private System.Windows.Forms.Label lblBackupPath;
        private System.Windows.Forms.TabPage tabPageNguoiDung;
        private System.Windows.Forms.GroupBox grpTaoUser;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnTaoUser;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtLoginName;
        private System.Windows.Forms.Label lblLoginName;
    }
}