using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UngDungQLKS
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        private void Login_Load(object sender, EventArgs e)
        {
            LoadChucVuToComboBox();
        }
        private void LoadChucVuToComboBox()
        {
            using (SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********"))
            {
                conn.Open();
                string query = "SELECT MaCV, TenCV FROM ChucVu";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmb_MaCV.DataSource = dt;
                cmb_MaCV.DisplayMember = "TenCV";
                cmb_MaCV.ValueMember = "MaCV";
            }
        }

        private void btn_DN_Click(object sender, EventArgs e)
        {
            string user = txt_Tk.Text.Trim();
            string pass = txt_Mk.Text.Trim();

            if (user == "" || pass == "")
            {
                MessageBox.Show("Nhập đầy đủ tài khoản và mật khẩu!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(
                @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********"))
            {
                conn.Open();

                string query = @"SELECT * FROM DangNhap dn, ChucVu cv where dn.MaCV = cv.MaCV AND DN.TenDangNhap = @user AND DN.MatKhau = @pass ";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", user);
                cmd.Parameters.AddWithValue("@pass", pass);

                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                    return;
                }

                string chucvu = cmb_MaCV.Text;
                reader.Close();

                Form fm = null;

                switch (chucvu)
                {
                    case "Nhân viên phục vụ":
                        fm = new Form_NhanVien();
                        break;

                    case "Quản trị viên":
                        fm = new Form_QuanTriVien();
                        break;

                    case "Khách hàng":
                        string maKH = LayMaKHTuUsername(user);
                        if (string.IsNullOrEmpty(maKH))
                        {
                            MessageBox.Show("Tài khoản này chưa liên kết với hồ sơ Khách hàng nào!");
                            return;
                        }
                        fm = new Form_KhachHang(maKH);
                        break;

                    case "Quản lí":
                        fm = new Form_QuanLi();
                        break;

                    default:
                        MessageBox.Show("Chức vụ không hợp lệ trong hệ thống!");
                        return;
                }

                fm.Show();
                this.Hide();
            }
        }
        

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btn_Dk_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo form đăng ký
            Registercs frmDK = new Registercs();

            // 2. Ẩn form đăng nhập đi cho gọn (Tùy chọn)
            this.Hide();

            // 3. Mở form đăng ký lên (Dùng ShowDialog để bắt buộc xử lý xong mới quay lại)
            frmDK.ShowDialog();

            // 4. Sau khi form đăng ký tắt đi, hiện lại form đăng nhập
            this.Show();
        }

        private string LayMaKHTuUsername(string username)
        {
            string maKH = "";
            try
            {
                // Dùng lại chuỗi kết nối y hệt của bạn ấy để tránh lỗi
                using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********"))
                {
                    conn.Open();
                    // Logic: DangNhap -> DangKi (qua MaUser) -> KhachHang (qua SoDienThoai)
                    string query = @"
                SELECT TOP 1 kh.MaKH 
                FROM KhachHang kh
                JOIN DangKi dk ON kh.SoDienThoai = dk.SoDienThoai
                JOIN DangNhap dn ON dk.MaUser = dn.MaUser
                WHERE dn.TenDangNhap = @user";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", username);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        maKH = result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy thông tin khách: " + ex.Message);
            }
            return maKH;
        }

    }
}
