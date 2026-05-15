using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace UngDungQLKS
{
    public partial class Form_QuanTriVien : Form
    {
        SqlConnection conn;
        private const string DatabaseName = "QLKS";
        private readonly string connectionString = @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********";
        public Form_QuanTriVien()
        {
            InitializeComponent();
            conn = new SqlConnection(connectionString);
            LoadRolesToCombobox();
        }
        private void ExecuteSqlCommands(string[] sqlCommands)
        {
            using (SqlConnection localConn = new SqlConnection(connectionString))
            {
                localConn.Open();
                SqlTransaction transaction = localConn.BeginTransaction();

                try
                {
                    foreach (string sql in sqlCommands)
                    {
                        using (SqlCommand cmd = new SqlCommand(sql, localConn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception(ex.Message, ex);
                }
            }
        }
        private void ExecuteDirectSql(string sqlCommand)
        {
            using (SqlConnection localConn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sqlCommand, localConn))
                {
                    localConn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void LoadRolesToCombobox()
        {
            cboRole.Items.Add(new { Name = "Quản lý", SqlRole = "Role_QuanLy" });
            cboRole.Items.Add(new { Name = "Nhân viên", SqlRole = "Role_NhanVien" });
            cboRole.Items.Add(new { Name = "Khách hàng", SqlRole = "Role_KhachHang" });
            cboRole.DisplayMember = "Name";
            cboRole.SelectedIndex = 0;
        }
        private void Form_QuanTriVien_Load(object sender, EventArgs e)
        {

        }

        private void btnTaoUser_Click(object sender, EventArgs e)
        {
            string loginName = txtLoginName.Text.Trim();
            string password = txtPassword.Text;
            string userName = txtUserName.Text.Trim();
            string sqlRole = (cboRole.SelectedItem as dynamic)?.SqlRole; 
            if (string.IsNullOrEmpty(loginName) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(userName) || sqlRole == null)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin Login, Password, User Name và chọn Role.", "Lỗi");
                return;
            }

            try
            {
                string[] userCreationCommands = new string[]
                {
                    $"CREATE LOGIN {loginName} WITH PASSWORD = N'{password}'",
                    $"CREATE USER {userName} FOR LOGIN {loginName}",
                    $"EXEC sp_addrolemember '{sqlRole}', '{userName}'"
                };

                ExecuteSqlCommands(userCreationCommands);

                MessageBox.Show($"Tạo tài khoản và gán Role '{sqlRole}' thành công cho user '{userName}'.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo User và Role: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChonDuongDan_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDlg = new FolderBrowserDialog();
            if (folderDlg.ShowDialog() == DialogResult.OK)
            {
                txtDuongDanBackup.Text = folderDlg.SelectedPath;
            }
        }

        private void btnThucHienBackup_Click(object sender, EventArgs e)
        {
            string duongDan = txtDuongDanBackup.Text.Trim();
            if (string.IsNullOrEmpty(duongDan))
            {
                MessageBox.Show("Vui lòng chọn đường dẫn lưu file backup.", "Lỗi");
                return;
            }

            try
            {
                string fileName = $"{DatabaseName}_Full_{DateTime.Now:yyyyMMdd_HHmm}.bak";
                string fullPath = Path.Combine(duongDan, fileName);
                string sqlBackup = $@"BACKUP DATABASE {DatabaseName} TO DISK = '{fullPath}' WITH INIT, NAME = 'Full Backup {DatabaseName}'";

                ExecuteDirectSql(sqlBackup);

                MessageBox.Show($"Backup CSDL thành công vào: {fullPath}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Backup: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChonFileRestore_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDlg = new OpenFileDialog();
            openFileDlg.Filter = "SQL Backup Files (*.bak)|*.bak";
            if (openFileDlg.ShowDialog() == DialogResult.OK)
            {
                txtDuongDanRestore.Text = openFileDlg.FileName;
            }
        }

        private void btnThucHienRestore_Click(object sender, EventArgs e)
        {
            string filePath = txtDuongDanRestore.Text.Trim();
            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("Vui lòng chọn file (.bak) để khôi phục.");
                return;
            }

            try
            {
                string[] restoreCommands = new string[]
                {
                    $@"ALTER DATABASE {DatabaseName} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;",
                    $@"RESTORE DATABASE {DatabaseName} FROM DISK = '{filePath}' WITH REPLACE, STATS = 10;",
                    $@"ALTER DATABASE {DatabaseName} SET MULTI_USER;"
                };

                ExecuteSqlCommands(restoreCommands);
                MessageBox.Show("Khôi phục (Restore) CSDL thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khôi phục CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                try
                {
                    ExecuteDirectSql($@"ALTER DATABASE {DatabaseName} SET MULTI_USER;");
                }
                catch { /* Bỏ qua lỗi */ }
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            this.Close();
            l.Show();
        }
    }
}
