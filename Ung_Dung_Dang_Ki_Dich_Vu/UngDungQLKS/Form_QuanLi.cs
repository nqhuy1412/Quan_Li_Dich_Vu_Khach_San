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
    public partial class Form_QuanLi : Form
    {
        private readonly SqlConnection conn =
            new SqlConnection(@"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********");
        public Form_QuanLi()
        {
            InitializeComponent();
        }

        private void Form_QuanLi_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDichVu()
        {
            try
            {
                string sql = "SELECT * FROM DichVu";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataviewQuanLyDichVu.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị dữ liệu: " + ex.Message);
            }
        }

        private void btnThemDichVu_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"INSERT INTO DichVu (MaDV, TenDV, GiaDV, MoTa, GioPhucVu, TrangThai)
                               VALUES (@Ma, @Ten, @Gia, @MoTa, @Gio, @TrangThai)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", txtMaDichVu.Text);
                cmd.Parameters.AddWithValue("@Ten", txtTenDichVu.Text);
                cmd.Parameters.AddWithValue("@Gia", txtGiaDichVu.Text);
                cmd.Parameters.AddWithValue("@MoTa", txtMotaDichVu.Text);
                cmd.Parameters.AddWithValue("@Gio", txtGioDichVu.Text);
                cmd.Parameters.AddWithValue("@TrangThai", txtTrangThai.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Thêm dịch vụ thành công!");
                LoadDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dịch vụ:\n" + ex.Message);
                conn.Close();
            }
        }

        private void btnXoaDichVu_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa dịch vụ này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                == DialogResult.No) return;

            try
            {
                string sql = "DELETE FROM DichVu WHERE MaDV=@Ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", txtMaDichVu.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Xóa thành công!");
                LoadDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa:\n" + ex.Message);
                conn.Close();
            }
        }

        private void btnSuaDichVu_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"UPDATE DichVu SET 
                               TenDV=@Ten, GiaDV=@Gia, MoTa=@MoTa, 
                               GioPhucVu=@Gio, TrangThai=@TrangThai
                               WHERE MaDV=@Ma";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", txtMaDichVu.Text);
                cmd.Parameters.AddWithValue("@Ten", txtTenDichVu.Text);
                cmd.Parameters.AddWithValue("@Gia", txtGiaDichVu.Text);
                cmd.Parameters.AddWithValue("@MoTa", txtMotaDichVu.Text);
                cmd.Parameters.AddWithValue("@Gio", txtGioDichVu.Text);
                cmd.Parameters.AddWithValue("@TrangThai", txtTrangThai.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Sửa dịch vụ thành công!");
                LoadDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa:\n" + ex.Message);
                conn.Close();
            }
        }

        private void dataviewQuanLyDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dataviewQuanLyDichVu.Rows[e.RowIndex];

            txtMaDichVu.Text = r.Cells["MaDV"].Value.ToString();
            txtTenDichVu.Text = r.Cells["TenDV"].Value.ToString();
            txtGiaDichVu.Text = r.Cells["GiaDV"].Value.ToString();
            txtMotaDichVu.Text = r.Cells["MoTa"].Value.ToString();
            txtGioDichVu.Text = r.Cells["GioPhucVu"].Value.ToString();
            txtTrangThai.Text = r.Cells["TrangThai"].Value.ToString();
        }
        private void OpenForm(Form f)
        {
            f.Show();
            this.Hide();
        }

        private void btnKhovattu_Click(object sender, EventArgs e)
        {
            OpenForm(new Form_QLKhoVatTu());
        }

        private void btnNhanvien_Click(object sender, EventArgs e)
        {
            OpenForm(new Form_QLNhanVien());
        }

        private void btnKhachhang_Click(object sender, EventArgs e)
        {
            OpenForm(new Form_QLKhachHang());
        }

        private void btnThongke_Click(object sender, EventArgs e)
        {
            OpenForm(new Form_QLThongKe());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                OpenForm(new Login());
            }
        }
    }
}
