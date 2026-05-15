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
    public partial class Form_CaLamViec : Form
    {
        // Kết nối SQL toàn cục
        private SqlConnection conn;

        public Form_CaLamViec()
        {
            InitializeComponent();
            conn = new SqlConnection(@"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********");
        }

        private void Form_CaLamViec_Load(object sender, EventArgs e)
        {
            LoadDataCaLamViec();
        }

        // Hàm load dữ liệu CaLamViec vào DataGridView
        private void LoadDataCaLamViec()
        {
            try
            {
                string query = "SELECT * FROM CaLamViec";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                // Optional: tự động điều chỉnh cột
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        // Nút Xem dữ liệu
        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadDataCaLamViec();
        }

        // Xử lý khi click vào 1 dòng trong DataGridView
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                cbMaCa.Text = row.Cells["MaCa"].Value.ToString();
                cbMaNV.Text = row.Cells["MaNV"].Value.ToString();
                dtpNgayLam.Value = Convert.ToDateTime(row.Cells["NgayLam"].Value);
                txtGioBatDau.Text = row.Cells["GioBatDau"].Value.ToString();
                txtGioKetThuc.Text = row.Cells["GioKetThuc"].Value.ToString();
            }
        }
        private void btnDichVu_Click(object sender, EventArgs e)
        {
            Form_NhanVien f = new Form_NhanVien();
            this.Close();
            f.Show();   // mở cửa sổ mới
        }

        private void Form_CaLamViec_Load_1(object sender, EventArgs e)
        {

        }
    }
}
