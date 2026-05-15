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
    public partial class Registercs : Form
    {
        private string connectionString = @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********";
        public Registercs()
        {
            InitializeComponent();
        }

        private void Registercs_Load(object sender, EventArgs e)
        {

        }
        private string TaoMaUser(SqlConnection conn)
        {
            string sql = "SELECT TOP 1 MaUser FROM DangNhap ORDER BY MaUser DESC";
            SqlCommand cmd = new SqlCommand(sql, conn);

            object result = cmd.ExecuteScalar();

            if (result == null)
                return "US001";

            string maMax = result.ToString();
            int so = int.Parse(maMax.Substring(2, 3));
            so++;

            return "US" + so.ToString("000");
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            
        }

        private void btn_BackLogin_Click(object sender, EventArgs e)
        {
            
        }

        private void btn_Them_Click_1(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string email = txtEmail.Text.Trim();
            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text.Trim();
            string confirmPass = txtXacNhanMK.Text.Trim();
            string cmnd = txtCMND.Text.Trim();

            string gioiTinh = "Nam"; 
            if (rdoNu.Checked)
            {
                gioiTinh = "Nữ";
            }

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(sdt) ||
                string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) ||
                string.IsNullOrEmpty(cmnd))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin bắt buộc:\n- Họ tên\n- SĐT\n- CMND/CCCD\n- Tên đăng nhập\n- Mật khẩu",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pass != confirmPass)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Database: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SqlTransaction transaction = conn.BeginTransaction(); 

                try
                {
                    Random rnd = new Random();
                    int num = rnd.Next(100, 999);

                    string maKH = "KH" + num.ToString();    
                    string maUser = "US" + num.ToString();  
                    string sqlKH = "INSERT INTO KhachHang (MaKH, HoTen, SoDienThoai, CMND_CCCD, GioiTinh) VALUES (@MaKH, @HoTen, @SDT, @CMND, @GioiTinh)";

                    SqlCommand cmdKH = new SqlCommand(sqlKH, conn, transaction);
                    cmdKH.Parameters.AddWithValue("@MaKH", maKH);
                    cmdKH.Parameters.AddWithValue("@HoTen", hoTen);
                    cmdKH.Parameters.AddWithValue("@SDT", sdt);
                    cmdKH.Parameters.AddWithValue("@CMND", cmnd);
                    cmdKH.Parameters.AddWithValue("@GioiTinh", gioiTinh);

                    cmdKH.ExecuteNonQuery();
                    string sqlDN = "INSERT INTO DangNhap (MaUser, TenDangNhap, MatKhau, MaCV) VALUES (@MaUser, @User, @Pass, 'CV005')";

                    SqlCommand cmdDN = new SqlCommand(sqlDN, conn, transaction);
                    cmdDN.Parameters.AddWithValue("@MaUser", maUser);
                    cmdDN.Parameters.AddWithValue("@User", user);
                    cmdDN.Parameters.AddWithValue("@Pass", pass);
                    cmdDN.ExecuteNonQuery();
                    string sqlDK = "INSERT INTO DangKi (MaUser, HoTen, Email, SoDienThoai, MaCV) VALUES (@MaUser, @HoTen, @Email, @SDT, 'CV005')";

                    SqlCommand cmdDK = new SqlCommand(sqlDK, conn, transaction);
                    cmdDK.Parameters.AddWithValue("@MaUser", maUser);
                    cmdDK.Parameters.AddWithValue("@HoTen", hoTen);
                    cmdDK.Parameters.AddWithValue("@Email", email);
                    cmdDK.Parameters.AddWithValue("@SDT", sdt);
                    cmdDK.ExecuteNonQuery();

                    string[] listTenKM = {
                        "Giảm giá Spa", "Giảm Buffet", "Khuyến mãi Gym", "Thuê xe ưu đãi", "Giảm giặt ủi",
                        "Buffet cuối tuần", "Giảm Massage", "Tặng nước uống", "Giảm giá Karaoke", "Khuyến mãi Hồ bơi"
                    };

                    string[] listMoTa = {
                        "Giảm 20% cho dịch vụ Spa", "Buffet sáng giảm 10%", "Giảm giá 15% tập Gym", "Giảm 25% thuê xe 4 chỗ", "Giảm 30% dịch vụ giặt ủi",
                        "Buffet hải sản giảm 20%", "Massage đá nóng giảm 15%", "Giảm 5% khi dùng Buffet hải sản", "Giảm 40% dịch vụ Karaoke", "Giảm 50% vé hồ bơi"
                    };

                    int[] listGiaTri = { 20, 10, 15, 25, 30, 20, 15, 5, 40, 50 };

                    string[] listMaDV = {
                        "DV001", "DV004", "DV003", "DV005", "DV006",
                        "DV013", "DV011", "DV013", "DV018", "DV008"
                    };

                    int index = rnd.Next(0, 10);

                    string tenKMMayMan = listTenKM[index];
                    string moTaMayMan = listMoTa[index];
                    int giaTriMayMan = listGiaTri[index];
                    string maDVMayMan = listMaDV[index]; 
                    string maKMRieng = "KM" + rnd.Next(100, 999).ToString();

                    DateTime ngayBD = DateTime.Now;
                    DateTime ngayKT = DateTime.Now.AddDays(30);

                    string sqlKM = @"INSERT INTO KhuyenMai (MaKM, TenKM, MoTa, GiaTriGiam, NgayBatDau, NgayKetThuc, MaKH, TrangThai, MaDV) 
                                     VALUES (@MaKM, @TenKM, @MoTa, @GiaTri, @NgayBD, @NgayKT, @MaKH, N'Đang áp dụng', @MaDV)";

                    SqlCommand cmdKM = new SqlCommand(sqlKM, conn, transaction);
                    cmdKM.Parameters.AddWithValue("@MaKM", maKMRieng);
                    cmdKM.Parameters.AddWithValue("@TenKM", tenKMMayMan);
                    cmdKM.Parameters.AddWithValue("@MoTa", moTaMayMan);
                    cmdKM.Parameters.AddWithValue("@GiaTri", giaTriMayMan);
                    cmdKM.Parameters.AddWithValue("@NgayBD", ngayBD);
                    cmdKM.Parameters.AddWithValue("@NgayKT", ngayKT);
                    cmdKM.Parameters.AddWithValue("@MaKH", maKH);
                    cmdKM.Parameters.AddWithValue("@MaDV", maDVMayMan); 

                    cmdKM.ExecuteNonQuery();


                    transaction.Commit(); 

                    MessageBox.Show("Đăng ký tài khoản thành công!\nBạn có thể đăng nhập ngay.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                

                    this.Close(); 
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    if (ex.Message.Contains("PRIMARY KEY"))
                        MessageBox.Show("Lỗi hệ thống: Trùng mã sinh tự động. Vui lòng thử lại.", "Lỗi DB");
                    else if (ex.Message.Contains("UNIQUE") && ex.Message.Contains("TenDangNhap"))
                        MessageBox.Show("Tên đăng nhập này đã có người sử dụng. Vui lòng chọn tên khác.", "Trùng lặp");
                    else if (ex.Message.Contains("UNIQUE") && (ex.Message.Contains("CMND") || ex.Message.Contains("CCCD")))
                        MessageBox.Show("Số CMND/CCCD này đã tồn tại trong hệ thống.", "Trùng lặp");
                    else if (ex.Message.Contains("UNIQUE") && ex.Message.Contains("SoDienThoai"))
                        MessageBox.Show("Số điện thoại này đã được đăng ký.", "Trùng lặp");
                    else
                        MessageBox.Show("Lỗi đăng ký: " + ex.Message, "Lỗi không xác định");
                }
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
                var f = new Login();
                f.Show();
                this.Hide();
            
        }
    }
}
