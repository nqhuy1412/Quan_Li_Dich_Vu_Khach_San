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
    public partial class Form_QLNhanVien : Form
    {
        private readonly string connectionString =
            @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********";
        public Form_QLNhanVien()
        {
            InitializeComponent();
        }

        private void Form_QLNhanVien_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            btnThemNV.Click += btnThemNV_Click;
            btnSuaNV.Click += btnSuaNV_Click;
            btnXoaNV.Click += btnXoaNV_Click;
            btnTimKiemNV.Click += btnTimKiemNV_Click;
            btnHienThiDuLieu.Click += btnHienThiDuLieu_Click;

            dataviewQuanLiNhanVien.CellClick += dataviewQuanLiNhanVien_CellClick;
        }
        private void LoadNhanVien()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "SELECT MaNV, HoTen, NgaySinh, SoDienThoai, DiaChi, Luong, MaCV FROM NhanVien";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataviewQuanLiNhanVien.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã nhân viên.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtHoTenNhanVien.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ tên.");
                return false;
            }
            return true;
        }

        private void btnThemNV_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql =
                        @"INSERT INTO NhanVien(MaNV, HoTen, NgaySinh, SoDienThoai,
                                              DiaChi, Luong, MaCV)
                          VALUES(@MaNV, @HoTen, @NgaySinh, @SoDienThoai,
                                 @DiaChi, @Luong, @MaCV)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", txtMaNhanVien.Text);
                        cmd.Parameters.AddWithValue("@HoTen", txtHoTenNhanVien.Text);
                        cmd.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoai.Text);
                        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                        cmd.Parameters.AddWithValue("@MaCV", txtMaCV.Text);

                        if (string.IsNullOrWhiteSpace(maskedTextBoxNgaySinh.Text))
                            cmd.Parameters.AddWithValue("@NgaySinh", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@NgaySinh",
                                DateTime.Parse(maskedTextBoxNgaySinh.Text));

                        if (string.IsNullOrWhiteSpace(txtLuong.Text))
                            cmd.Parameters.AddWithValue("@Luong", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@Luong",
                                decimal.Parse(txtLuong.Text));

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadNhanVien();
                MessageBox.Show("Thêm nhân viên thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnSuaNV_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql =
                        @"UPDATE NhanVien SET 
                            HoTen=@HoTen, 
                            NgaySinh=@NgaySinh,
                            SoDienThoai=@SoDienThoai,
                            DiaChi=@DiaChi,
                            Luong=@Luong,
                            MaCV=@MaCV
                          WHERE MaNV=@MaNV";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", txtMaNhanVien.Text);
                        cmd.Parameters.AddWithValue("@HoTen", txtHoTenNhanVien.Text);
                        cmd.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoai.Text);
                        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                        cmd.Parameters.AddWithValue("@MaCV", txtMaCV.Text);

                        if (string.IsNullOrWhiteSpace(maskedTextBoxNgaySinh.Text))
                            cmd.Parameters.AddWithValue("@NgaySinh", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@NgaySinh",
                                DateTime.Parse(maskedTextBoxNgaySinh.Text));

                        if (string.IsNullOrWhiteSpace(txtLuong.Text))
                            cmd.Parameters.AddWithValue("@Luong", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@Luong",
                                decimal.Parse(txtLuong.Text));

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadNhanVien();
                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void btnXoaNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
            {
                MessageBox.Show("Chọn nhân viên để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa?",
                "Xóa", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM NhanVien WHERE MaNV=@MaNV";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", txtMaNhanVien.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadNhanVien();
                MessageBox.Show("Xóa thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private void btnTimKiemNV_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql =
                    @"SELECT * FROM NhanVien 
                      WHERE MaNV LIKE @kw OR HoTen LIKE @kw";

                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataviewQuanLiNhanVien.DataSource = dt;
                }
            }
        }

        private void btnHienThiDuLieu_Click(object sender, EventArgs e)
        {
            LoadNhanVien();
            txtTimKiem.Clear();
            MessageBox.Show("Đã hiển thị toàn bộ dữ liệu!");
        }

        private void dataviewQuanLiNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?",
                "Đăng xuất", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new Login().Show();
                this.Hide();
            }
        }

        private void btnKhoVatTu_Click(object sender, EventArgs e)
        {
            new Form_QLKhoVatTu().Show();
            this.Hide();
        }

        private void btnDichVu_Click(object sender, EventArgs e)
        {
            new Form_QuanLi().Show();
            this.Hide();
        }

        private void btnQLKhachHang_Click(object sender, EventArgs e)
        {
            new Form_QLKhachHang().Show();
            this.Hide();
        }

        private void btnQLThongKe_Click(object sender, EventArgs e)
        {
            new Form_QLThongKe().Show();
            this.Hide();
        }

        private void dataviewQuanLiNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dataviewQuanLiNhanVien.Rows[e.RowIndex];

            txtMaNhanVien.Text = r.Cells["MaNV"].Value?.ToString();
            txtHoTenNhanVien.Text = r.Cells["HoTen"].Value?.ToString();
            txtSoDienThoai.Text = r.Cells["SoDienThoai"].Value?.ToString();
            txtDiaChi.Text = r.Cells["DiaChi"].Value?.ToString();
            txtLuong.Text = r.Cells["Luong"].Value?.ToString();
            txtMaCV.Text = r.Cells["MaCV"].Value?.ToString();

            if (r.Cells["NgaySinh"].Value != DBNull.Value)
                maskedTextBoxNgaySinh.Text =
                    Convert.ToDateTime(r.Cells["NgaySinh"].Value).ToString("yyyy-MM-dd");
            else
                maskedTextBoxNgaySinh.Text = "";
        }
    }
}
