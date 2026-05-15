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
    public partial class Form_QLThongKe : Form
    {
        private readonly string connectionString =
            @"Data Source=DESKTOP-TNCJ88D\SQLEXPRESS;Initial Catalog=QLKS;User ID=sa;Password=***********";
        public Form_QLThongKe()
        {
            InitializeComponent();
        }

        private void Form_QLThongKe_Load(object sender, EventArgs e)
        {
            LoadDoanhThu();
            LoadKhachTheoLoai();
            LoadVatTu();
        }
        void LoadDoanhThu()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                            SELECT MONTH(NgayThanhToan) AS Thang,
                                   SUM(TongTien) AS DoanhThu
                            FROM ThanhToanDV 
                            GROUP BY MONTH(NgayThanhToan)
                            ORDER BY Thang";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDoanhThu.DataSource = dt;
            }
        }

        void LoadKhachTheoLoai()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        CASE 
                            WHEN DATEDIFF(YEAR, NgaySinh, GETDATE()) < 25 THEN N'Giới trẻ'
                            WHEN DATEDIFF(YEAR, NgaySinh, GETDATE()) BETWEEN 25 AND 45 THEN N'Trung niên'
                            ELSE N'Lớn tuổi'
                        END AS LoaiKH, 
                        COUNT(*) AS SoLuong
                    FROM KhachHang
                    GROUP BY 
                        CASE 
                            WHEN DATEDIFF(YEAR, NgaySinh, GETDATE()) < 25 THEN N'Giới trẻ'
                            WHEN DATEDIFF(YEAR, NgaySinh, GETDATE()) BETWEEN 25 AND 45 THEN N'Trung niên'
                            ELSE N'Lớn tuổi'
                        END";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                chartLoaiKH.Series["Series1"].Points.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    chartLoaiKH.Series["Series1"].Points.AddXY(
                        row["LoaiKH"].ToString(),
                        Convert.ToInt32(row["SoLuong"])
                    );
                }
            }
        }

        void LoadVatTu()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MaVT, TenVT, SoLuongTon, DonViTinh, NgayNhap
                    FROM KhoVatTu"; 

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvVatTu.DataSource = dt;
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn đăng xuất?",
                "Đăng xuất", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                new Login().Show();
                this.Hide();
            }
        }

        private void btn_KhoVatTu_Click(object sender, EventArgs e)
        {
            new Form_QLKhoVatTu().Show();
            this.Hide();
        }

        private void btnQLNhanVien_Click(object sender, EventArgs e)
        {
            new Form_QLNhanVien().Show();
            this.Hide();
        }

        private void btnQLKhachHang_Click(object sender, EventArgs e)
        {
            new Form_QLKhachHang().Show();
            this.Hide();
        }

        private void btnDichVu_Click(object sender, EventArgs e)
        {
            new Form_QuanLi().Show();
            this.Hide();
        }
    }
}
