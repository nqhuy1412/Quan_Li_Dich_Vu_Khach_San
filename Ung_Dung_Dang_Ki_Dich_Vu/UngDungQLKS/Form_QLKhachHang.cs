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
    public partial class Form_QLKhachHang : Form
    {
        private readonly string connectionString =
            @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********";
        public Form_QLKhachHang()
        {
            InitializeComponent();
            this.Load += Form_QLKhachHang_Load;
            btnThemKH.Click += btnThemKH_Click;
            btnSuaKH.Click += btnSuaKH_Click;
            btnXoaKH.Click += btnXoaKH_Click;
            btnTimKiemKH.Click += btnTimKiemKH_Click;
            btnHienThiDuLieuKH.Click += btnHienThiDuLieuKH_Click;
            dataviewQuanLiKhachHang.CellClick += dataviewQuanLiKhachHang_CellClick;

            // Điều hướng
            btnDichVu.Click += btnDichVu_Click;
            btnKhovattu.Click += btnKhovattu_Click;
            btnNhanvien.Click += btnNhanvien_Click;
            btnThongke.Click += btnThongke_Click;
            btnDangXuat.Click += btnDangXuat_Click;
        }

        private void Form_QLKhachHang_Load(object sender, EventArgs e)
        {            
            LoadKhachHang();
        }
        private void LoadKhachHang()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "SELECT MaKH, HoTen, NgaySinh, GioiTinh, CMND_CCCD, SoDienThoai, DiaChi FROM KhachHang";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataviewQuanLiKhachHang.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaKhachHang.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã khách hàng.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKhachHang.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtHoTenKhachHang.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ tên khách hàng.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTenKhachHang.Focus();
                return false;
            }
            return true;
        }

        private void btnThemKH_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"INSERT INTO KhachHang (MaKH, HoTen, NgaySinh, GioiTinh, CMND_CCCD, SoDienThoai, DiaChi)
                                   VALUES (@MaKH, @HoTen, @NgaySinh, @GioiTinh, @CMND, @SDT, @DiaChi)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", txtMaKhachHang.Text.Trim());
                        cmd.Parameters.AddWithValue("@HoTen", txtHoTenKhachHang.Text.Trim());

                        if (string.IsNullOrWhiteSpace(maskedTextBoxNgaySinhKH.Text))
                            cmd.Parameters.AddWithValue("@NgaySinh", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@NgaySinh", DateTime.Parse(maskedTextBoxNgaySinhKH.Text));

                        cmd.Parameters.AddWithValue("@GioiTinh", string.IsNullOrWhiteSpace(txtGioiTinh.Text) ? (object)DBNull.Value : txtGioiTinh.Text.Trim());
                        cmd.Parameters.AddWithValue("@CMND", string.IsNullOrWhiteSpace(txtCCCD.Text) ? (object)DBNull.Value : txtCCCD.Text.Trim());
                        cmd.Parameters.AddWithValue("@SDT", string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ? (object)DBNull.Value : txtSoDienThoai.Text.Trim());
                        cmd.Parameters.AddWithValue("@DiaChi", string.IsNullOrWhiteSpace(txtDiaChiKH.Text) ? (object)DBNull.Value : txtDiaChiKH.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKhachHang();
                ClearFields();
            }
            catch (SqlException sx)
            {
                MessageBox.Show("Lỗi SQL khi thêm: " + sx.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaKH_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"UPDATE KhachHang SET 
                                    HoTen = @HoTen,
                                    NgaySinh = @NgaySinh,
                                    GioiTinh = @GioiTinh,
                                    CMND_CCCD = @CMND,
                                    SoDienThoai = @SDT,
                                    DiaChi = @DiaChi
                                   WHERE MaKH = @MaKH";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", txtMaKhachHang.Text.Trim());
                        cmd.Parameters.AddWithValue("@HoTen", txtHoTenKhachHang.Text.Trim());

                        if (string.IsNullOrWhiteSpace(maskedTextBoxNgaySinhKH.Text))
                            cmd.Parameters.AddWithValue("@NgaySinh", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@NgaySinh", DateTime.Parse(maskedTextBoxNgaySinhKH.Text));

                        cmd.Parameters.AddWithValue("@GioiTinh", string.IsNullOrWhiteSpace(txtGioiTinh.Text) ? (object)DBNull.Value : txtGioiTinh.Text.Trim());
                        cmd.Parameters.AddWithValue("@CMND", string.IsNullOrWhiteSpace(txtCCCD.Text) ? (object)DBNull.Value : txtCCCD.Text.Trim());
                        cmd.Parameters.AddWithValue("@SDT", string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ? (object)DBNull.Value : txtSoDienThoai.Text.Trim());
                        cmd.Parameters.AddWithValue("@DiaChi", string.IsNullOrWhiteSpace(txtDiaChiKH.Text) ? (object)DBNull.Value : txtDiaChiKH.Text.Trim());

                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                        {
                            MessageBox.Show("Không tìm thấy Mã khách hàng để cập nhật.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show("Cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                LoadKhachHang();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaKH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKhachHang.Text))
            {
                MessageBox.Show("Chọn hoặc nhập Mã khách hàng để xóa.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM KhachHang WHERE MaKH = @MaKH";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", txtMaKhachHang.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                            MessageBox.Show("Không tìm thấy Mã khách hàng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Xóa thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                LoadKhachHang();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiemKH_Click(object sender, EventArgs e)
        {
            string kw = txtTimKiemKH.Text.Trim();

            if (string.IsNullOrEmpty(kw))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = @"
                        SELECT MaKH, HoTen, NgaySinh, GioiTinh, CMND_CCCD, SoDienThoai, DiaChi
                        FROM KhachHang
                        WHERE MaKH LIKE @kw OR HoTen LIKE @kw OR CMND_CCCD LIKE @kw OR SoDienThoai LIKE @kw OR DiaChi LIKE @kw
                    ";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@kw", "%" + kw + "%");
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataviewQuanLiKhachHang.DataSource = dt;

                        if (dt.Rows.Count == 0)
                            MessageBox.Show("Không tìm thấy dữ liệu phù hợp!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHienThiDuLieuKH_Click(object sender, EventArgs e)
        {
            LoadKhachHang();
            ClearFields();
        }

        private void dataviewQuanLiKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dataviewQuanLiKhachHang.Rows[e.RowIndex];

            txtMaKhachHang.Text = r.Cells["MaKH"].Value?.ToString();
            txtHoTenKhachHang.Text = r.Cells["HoTen"].Value?.ToString();

            if (r.Cells["NgaySinh"].Value != DBNull.Value && r.Cells["NgaySinh"].Value != null)
                maskedTextBoxNgaySinhKH.Text = Convert.ToDateTime(r.Cells["NgaySinh"].Value).ToString("yyyy-MM-dd");
            else
                maskedTextBoxNgaySinhKH.Text = "";

            txtGioiTinh.Text = r.Cells["GioiTinh"].Value?.ToString();
            txtCCCD.Text = r.Cells["CMND_CCCD"].Value?.ToString();
            txtSoDienThoai.Text = r.Cells["SoDienThoai"].Value?.ToString();
            txtDiaChiKH.Text = r.Cells["DiaChi"].Value?.ToString();
        }
        private void ClearFields()
        {
            txtMaKhachHang.Clear();
            txtHoTenKhachHang.Clear();
            maskedTextBoxNgaySinhKH.Clear();
            txtGioiTinh.Clear();
            txtCCCD.Clear();
            txtSoDienThoai.Clear();
            txtDiaChiKH.Clear();
            txtTimKiemKH.Clear();
        }

        private void btnDichVu_Click(object sender, EventArgs e)
        {
            var f = new Form_QuanLi();
            f.Show();
            this.Hide();
        }

        private void btnKhovattu_Click(object sender, EventArgs e)
        {
            var f = new Form_QLKhoVatTu();
            f.Show();
            this.Hide();
        }

        private void btnNhanvien_Click(object sender, EventArgs e)
        {
            var f = new Form_QLNhanVien();
            f.Show();
            this.Hide();
        }

        private void btnThongke_Click(object sender, EventArgs e)
        {
            var f = new Form_QLThongKe();
            f.Show();
            this.Hide();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var f = new Login();
                f.Show();
                this.Hide();
            }
        }
    }
}
