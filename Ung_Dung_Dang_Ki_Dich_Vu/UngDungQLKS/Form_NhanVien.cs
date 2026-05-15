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
    public partial class Form_NhanVien : Form
    {
        SqlConnection conn;
        public Form_NhanVien()
        {
            InitializeComponent();
            conn = new SqlConnection(@"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********");
        }
        private void btnXem_Click(object sender, EventArgs e)
        {
            string conStr = @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********";

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "SELECT * FROM DichVu";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewDichVu.DataSource = dt;
            }
        }
        private void dataGridViewDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewDichVu.Rows[e.RowIndex];

                txtMaDV.Text = row.Cells["MaDV"].Value.ToString();
                txtTenDV.Text = row.Cells["TenDV"].Value.ToString();
                txtGiaDV.Text = row.Cells["GiaDV"].Value.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value.ToString();
                txtGioPhucVu.Text = row.Cells["GioPhucVu"].Value.ToString();
                cbTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
                cbMaLoaiDV.Text = row.Cells["MaLoaiDV"].Value.ToString();
            }
        }
        private void Form_NhanVien_Load(object sender, EventArgs e)
        {
            // Load trạng thái
            cbTrangThai.Items.Add("Còn");
            cbTrangThai.Items.Add("Hết");

            // Gọi hàm load loại dịch vụ
            LoadLoaiDichVu();
        }
        private void LoadLoaiDichVu()
        {
            string conStr = @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********";

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string query = "SELECT MaLoaiDV FROM LoaiDichVu";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cbMaLoaiDV.Items.Add(dr["MaLoaiDV"].ToString());
                }
            }
        }
        private void btnCaLamViec_Click(object sender, EventArgs e)
        {
            Form_CaLamViec f = new Form_CaLamViec();
            this.Close();
            f.Show();   // mở cửa sổ mới
        }
        private void dgvKhuyenMai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaKM.Text = dgvKhuyenMai.Rows[e.RowIndex].Cells["MaKM"].Value.ToString();
                txtTenKM.Text = dgvKhuyenMai.Rows[e.RowIndex].Cells["TenKM"].Value.ToString();
                txtMoTa2.Text = dgvKhuyenMai.Rows[e.RowIndex].Cells["MoTa"].Value.ToString();

                txtGiaTriGiam.Text = dgvKhuyenMai.Rows[e.RowIndex].Cells["GiaTriGiam"].Value.ToString();
                dtpNgayBatDau.Value = Convert.ToDateTime(dgvKhuyenMai.Rows[e.RowIndex].Cells["NgayBatDau"].Value);
                dtpNgayKetThuc.Value = Convert.ToDateTime(dgvKhuyenMai.Rows[e.RowIndex].Cells["NgayKetThuc"].Value);

                cbMaKH.Text = dgvKhuyenMai.Rows[e.RowIndex].Cells["MaKH"].Value.ToString();
                cbTrangThai2.Text = dgvKhuyenMai.Rows[e.RowIndex].Cells["TrangThai"].Value.ToString();
            }
        }
        private void btnXem2_Click(object sender, EventArgs e)
        {
            LoadData_KhuyenMai();
        }
        private void LoadData_KhuyenMai()
        {
            string query = "SELECT * FROM KhuyenMai";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvKhuyenMai.DataSource = dt;
        }

        private void LoadTrangThai2()
        {
            cbTrangThai2.Items.Clear();
            cbTrangThai2.Items.Add("Đang áp dụng");
            cbTrangThai2.Items.Add("Hết hạn");
            cbTrangThai2.SelectedIndex = 0;
        }
        private void LoadMaKH()
        {
            string query = "SELECT MaKH FROM KhachHang";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbMaKH.DataSource = dt;
            cbMaKH.DisplayMember = "MaKH";
            cbMaKH.ValueMember = "MaKH";
        }
        private void Form_KhuyenMai_Load(object sender, EventArgs e)
        {
            LoadData_KhuyenMai();
            LoadMaKH();
            LoadTrangThai2();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            this.Close();
            l.Show();
        }

        private void Form_NhanVien_Load_1(object sender, EventArgs e)
        {

        }
    }
}
