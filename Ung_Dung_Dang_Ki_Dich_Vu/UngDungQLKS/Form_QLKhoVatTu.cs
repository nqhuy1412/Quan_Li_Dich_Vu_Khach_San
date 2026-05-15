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
    public partial class Form_QLKhoVatTu : Form
    {
        private readonly string connectionString =
            @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********";
        public Form_QLKhoVatTu()
        {
            InitializeComponent();
        }
        
        private void Form_QLKhoVatTu_Load(object sender, EventArgs e)
        {
            LoadKhoVatTu();
        }
        private void LoadKhoVatTu()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "SELECT * FROM KhoVatTu";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataviewQuanLiKhoVatTu.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        private void btnThemVT_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"INSERT INTO KhoVatTu
                    (MaVatTu, TenVatTu, SoLuongTon, DonViTinh, NgayNhap, HanSuDung, NhaCungCap, MaChiTietDV)
                    VALUES (@Ma, @Ten, @SL, @DVT, @NgayNhap, @HSD, @NCC, @MaDV)";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@Ma", txtMaVatTu.Text);
                    cmd.Parameters.AddWithValue("@Ten", txtTenVatTu.Text);
                    cmd.Parameters.AddWithValue("@SL", txtSoLuongTon.Text);
                    cmd.Parameters.AddWithValue("@DVT", txtDonViTinh.Text);
                    cmd.Parameters.AddWithValue("@NgayNhap", maskedTextBoxNgayNhap.Text);
                    cmd.Parameters.AddWithValue("@HSD", maskedTextBoxHanSuDung.Text);
                    cmd.Parameters.AddWithValue("@NCC", txtNhaCungCap.Text);
                    cmd.Parameters.AddWithValue("@MaDV", txtMaChiTietDichVu.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm vật tư thành công!");
                LoadKhoVatTu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnXoaVT_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "DELETE FROM KhoVatTu WHERE MaVatTu=@Ma";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Ma", txtMaVatTu.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa thành công!");
                LoadKhoVatTu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private void btnSuaVT_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"UPDATE KhoVatTu SET
                        TenVatTu=@Ten,
                        SoLuongTon=@SL,
                        DonViTinh=@DVT,
                        NgayNhap=@NgayNhap,
                        HanSuDung=@HSD,
                        NhaCungCap=@NCC,
                        MaChiTietDV=@MaDV
                    WHERE MaVatTu=@Ma";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@Ma", txtMaVatTu.Text);
                    cmd.Parameters.AddWithValue("@Ten", txtTenVatTu.Text);
                    cmd.Parameters.AddWithValue("@SL", txtSoLuongTon.Text);
                    cmd.Parameters.AddWithValue("@DVT", txtDonViTinh.Text);
                    cmd.Parameters.AddWithValue("@NgayNhap", maskedTextBoxNgayNhap.Text);
                    cmd.Parameters.AddWithValue("@HSD", maskedTextBoxHanSuDung.Text);
                    cmd.Parameters.AddWithValue("@NCC", txtNhaCungCap.Text);
                    cmd.Parameters.AddWithValue("@MaDV", txtMaChiTietDichVu.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sửa thành công!");
                LoadKhoVatTu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void btnTimKiemVT_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            if (keyword == "")
            {
                MessageBox.Show("Vui lòng nhập từ khóa!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT * FROM KhoVatTu WHERE
                    MaVatTu LIKE @kw OR
                    TenVatTu LIKE @kw OR
                    SoLuongTon LIKE @kw OR
                    DonViTinh LIKE @kw OR
                    NgayNhap LIKE @kw OR
                    HanSuDung LIKE @kw OR
                    NhaCungCap LIKE @kw OR
                    MaChiTietDV LIKE @kw";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataviewQuanLiKhoVatTu.DataSource = dt;

                if (dt.Rows.Count == 0)
                    MessageBox.Show("Không tìm thấy!");
            }
        }

        private void dataviewQuanLiKhoVatTu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dataviewQuanLiKhoVatTu.Rows[e.RowIndex];
            txtMaVatTu.Text = r.Cells["MaVT"].Value?.ToString();
            txtTenVatTu.Text = r.Cells["TenVT"].Value?.ToString();
            txtSoLuongTon.Text = r.Cells["SoLuongTon"].Value?.ToString();
            txtDonViTinh.Text = r.Cells["DonViTinh"].Value?.ToString();
            maskedTextBoxNgayNhap.Text = r.Cells["NgayNhap"].Value?.ToString();
            maskedTextBoxHanSuDung.Text = r.Cells["HanSuDung"].Value?.ToString();
            txtNhaCungCap.Text = r.Cells["NhaCungCap"].Value?.ToString();
            txtMaChiTietDichVu.Text = r.Cells["MaChiTietDV"].Value?.ToString();
        }

        private void btnHienThiDuLieuVT_Click(object sender, EventArgs e)
        {
            LoadKhoVatTu();
        }

        private void btnDichVu_Click(object sender, EventArgs e)
        {
            new Form_QuanLi().Show();
            this.Hide();
        }

        private void btnNhanvien_Click(object sender, EventArgs e)
        {
            new Form_QLNhanVien().Show();
            this.Hide();
        }

        private void btnKhachhang_Click(object sender, EventArgs e)
        {
            new Form_QLKhachHang().Show();
            this.Hide();
        }

        private void btnThongke_Click(object sender, EventArgs e)
        {
            new Form_QLThongKe().Show();
            this.Hide();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                new Login().Show();
                this.Hide();
            }
        }
    }
}
