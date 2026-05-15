using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace UngDungQLKS
{
    public partial class Form_KhachHang : Form
    {
        private string MaKhachHang;
        private DataTable dtChiTietDV;
        public Form_KhachHang(string maKH_DangNhap)
        {
            InitializeComponent();

            this.MaKhachHang = maKH_DangNhap;

            // --- QUAN TRỌNG: Đăng ký sự kiện thủ công để tránh lỗi quên link trong Designer ---
            this.btnXemDV.Click += new EventHandler(this.btnXemDV_Click);
            this.btnXemKM.Click += new EventHandler(this.btnXemKM_Click);
            this.btnDangKyDV.Click += new EventHandler(this.btnDangKyDV_Click);
            this.btnThanhToan.Click += new EventHandler(this.btnThanhToan_Click);
            this.Load += new EventHandler(this.Form_KhachHang_Load); // Sự kiện load form
            this.btnLamMoiThanhToan.Click += new EventHandler(this.btnLamMoiThanhToan_Click);
            this.btnXemDV.Click += new EventHandler(this.btnXemDV_Click);


            SetupChiTietDonHangTable();
        }

        private void Form_KhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
            HienThiThongTinKhachHang();
        }

        private void SetupChiTietDonHangTable()
        {
            dtChiTietDV = new DataTable();
            dtChiTietDV.Columns.Add("MaDV", typeof(string));
            dtChiTietDV.Columns.Add("TenDV", typeof(string));
            dtChiTietDV.Columns.Add("SoLuong", typeof(int));
            dtChiTietDV.Columns.Add("GiamGiaCT", typeof(int));
            dtChiTietDV.Columns.Add("ThanhTien", typeof(decimal));
            dtChiTietDV.Columns.Add("MaNV", typeof(string));
        }

        private void LoadData()
        {
            dtpNgayDangKy.Value = DateTime.Now;

            // Tải dữ liệu
            LoadDichVu(string.Empty);
            LoadLichSuDichVu();
            LoadKhuyenMai();
        }

        private void LoadDichVu(string searchText)
        {
            // Câu lệnh SQL đã sửa để tìm theo MaDV hoặc TenDV
            string query = "SELECT MaDV, TenDV, GiaDV, GioPhucVu, TrangThai, MoTa FROM DichVu WHERE TrangThai = N'Còn'";

            if (!string.IsNullOrEmpty(searchText))
            {
                // Thêm điều kiện tìm kiếm cho cả Mã và Tên
                query += " AND (MaDV LIKE @searchText OR TenDV LIKE @searchText)";
            }

            SqlParameter searchParam = new SqlParameter("@searchText", $"%{searchText}%");
            DataTable dt = DBContext.ExecuteQuery(query, searchParam);

            dgvDichVu.DataSource = dt;

            // Cập nhật ComboBox Dịch vụ
            if (dt.Rows.Count > 0)
            {
                cboDichVu.DataSource = dt;
                cboDichVu.DisplayMember = "TenDV";
                cboDichVu.ValueMember = "MaDV";
                cboDichVu.SelectedIndex = -1;
            }

            // (Tùy chọn) AutoSize cột để đẹp hơn
            if (dgvDichVu.Columns.Count > 0) dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadKhuyenMai()
        {
            string query = @"
            SELECT MaKM, TenKM, MoTa, GiaTriGiam, NgayBatDau, NgayKetThuc, MaDV
            FROM KhuyenMai
            WHERE MaKH = @MaKH AND TrangThai = N'Đang áp dụng'
            ORDER BY GiaTriGiam DESC";

            DataTable dt = DBContext.ExecuteQuery(query, new SqlParameter("@MaKH", MaKhachHang));
            dgvKhuyenMai.DataSource = dt;
        }

        private void LoadLichSuDichVu()
        {
            string query = @"
            SELECT 
                PDV.NgaySuDung AS [Ngày sử dụng],
                DV.TenDV AS [Tên dịch vụ], 
                CTDV.SoLuong AS [Số lượng],
                (DV.GiaDV * CTDV.SoLuong * (100 - CTDV.GiamGia) / 100) AS [Thành tiền]
            FROM PhieuDichVu PDV
            JOIN ChiTietDichVu CTDV ON PDV.MaPhieuDV = CTDV.MaPhieuDV
            JOIN DichVu DV ON CTDV.MaDV = DV.MaDV
            WHERE PDV.MaKH = @MaKH
            ORDER BY PDV.NgaySuDung DESC";

            DataTable dt = DBContext.ExecuteQuery(query, new SqlParameter("@MaKH", MaKhachHang));
            dgvLichSu.DataSource = dt;

            // --- Thiết lập hiển thị cho Lịch sử ---
            if (dgvLichSu.Columns.Count > 0)
            {
                dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                // Định dạng cột Thành tiền có dấu phẩy ngăn cách hàng nghìn
                if (dgvLichSu.Columns.Contains("Thành tiền"))
                    dgvLichSu.Columns["Thành tiền"].DefaultCellStyle.Format = "N0";
            }
        }

        private void btnXemDV_Click(object sender, EventArgs e)
        {
            LoadDichVu(txtTimKiemDV.Text);
        }

        private void btnDangKyDV_Click(object sender, EventArgs e)
        {
            if (cboDichVu.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một dịch vụ để đăng ký.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra bảng chi tiết đã được khởi tạo chưa
            if (dtChiTietDV == null) SetupChiTietDonHangTable();

            string maDV = cboDichVu.SelectedValue.ToString();
            string tenDV = cboDichVu.Text;
            int soLuong = 1; // Mặc định là 1
            string maNV = "NV004"; // Nhân viên mặc định (Đảm bảo mã này có trong DB bảng NhanVien)
            int giamGiaCT = 0;

            // Lấy giá từ CSDL
            string queryGia = "SELECT GiaDV FROM DichVu WHERE MaDV = @MaDV";
            object giaResult = DBContext.ExecuteScalar(queryGia, new SqlParameter("@MaDV", maDV));

            if (giaResult == null || giaResult == DBNull.Value)
            {
                MessageBox.Show("Không tìm thấy giá dịch vụ.", "Lỗi DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal giaDV = Convert.ToDecimal(giaResult);
            decimal thanhTien = soLuong * giaDV * (1 - giamGiaCT / 100.0m);

            // Thêm vào DataTable tạm
            dtChiTietDV.Rows.Add(maDV, tenDV, soLuong, giamGiaCT, thanhTien, maNV);

            UpdateChiTietDonHang();
            CalculateTotal();
        }
        private void UpdateChiTietDonHang()
        {
            rtbChiTietDonHang.Clear();
            rtbChiTietDonHang.AppendText("CHI TIẾT ĐƠN HÀNG:\n");
            rtbChiTietDonHang.AppendText("---------------------------------\n");

            foreach (DataRow row in dtChiTietDV.Rows)
            {
                rtbChiTietDonHang.AppendText(
                    $"- {row["TenDV"]} (x{row["SoLuong"]}) : {Convert.ToDecimal(row["ThanhTien"]):N0} VNĐ\n");
            }
        }

        private void CalculateTotal()
        {
            if (dtChiTietDV.Rows.Count == 0)
            {
                txtTongTien.Text = "0 VNĐ";
                txtTongTienSauKM.Text = "0 VNĐ";
                return;
            }

            decimal tongTienGoc = 0;
            decimal tongTienSauKM = 0;

            // Duyệt qua từng dòng trong giỏ hàng để tính tiền riêng cho từng món
            foreach (DataRow row in dtChiTietDV.Rows)
            {
                string maDV = row["MaDV"].ToString();
                int soLuong = Convert.ToInt32(row["SoLuong"]);
                decimal thanhTienGoc = Convert.ToDecimal(row["ThanhTien"]); // Đây là tiền gốc (Giá x SL)

                tongTienGoc += thanhTienGoc;

                // --- TÍNH GIẢM GIÁ CHO RIÊNG DỊCH VỤ NÀY ---
                decimal phanTramGiam = 0;

                // Query tìm khuyến mãi chỉ áp dụng cho MaDV này
                string queryKM = @"
                    SELECT TOP 1 GiaTriGiam 
                    FROM KhuyenMai 
                    WHERE MaKH = @MaKH 
                      AND MaDV = @MaDV  -- Quan trọng: Phải khớp mã dịch vụ
                      AND @NgaySuDung BETWEEN NgayBatDau AND NgayKetThuc
                    ORDER BY GiaTriGiam DESC";

                object result = DBContext.ExecuteScalar(queryKM,
                    new SqlParameter("@MaKH", MaKhachHang),
                    new SqlParameter("@MaDV", maDV),
                    new SqlParameter("@NgaySuDung", dtpNgayDangKy.Value.Date));

                if (result != null && result != DBNull.Value)
                {
                    phanTramGiam = Convert.ToDecimal(result);
                }

                // Cộng dồn tiền sau khi đã giảm cho món này
                tongTienSauKM += thanhTienGoc * (1 - phanTramGiam / 100.0m);
            }

            // Hiển thị kết quả
            txtTongTien.Text = tongTienGoc.ToString("N0") + " VNĐ";
            txtTongTienSauKM.Text = tongTienSauKM.ToString("N0") + " VNĐ";
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dtChiTietDV == null || dtChiTietDV.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dịch vụ nào được đăng ký.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Chuẩn bị dữ liệu kiểu Table (TVP) để gửi xuống SQL
                DataTable dvChiTietTVP = new DataTable();
                dvChiTietTVP.Columns.Add("MaDV", typeof(string));
                dvChiTietTVP.Columns.Add("MaNV", typeof(string));
                dvChiTietTVP.Columns.Add("SoLuong", typeof(int));
                dvChiTietTVP.Columns.Add("GiamGia", typeof(int));

                foreach (DataRow row in dtChiTietDV.Rows)
                {
                    dvChiTietTVP.Rows.Add(
                        row["MaDV"],
                        row["MaNV"],
                        row["SoLuong"],
                        row["GiamGiaCT"]
                    );
                }

                // 2. Cấu hình tham số
                SqlParameter tvpParam = new SqlParameter("@DV_ChiTiet", dvChiTietTVP)
                {
                    SqlDbType = SqlDbType.Structured,
                    TypeName = "dbo.ChiTietDVType" // Phải khớp tên TYPE trong SQL
                };

                // 3. Gọi Stored Procedure
                DBContext.ExecuteNonQuery("sp_TaoPhieuVaThanhToan",
                    new SqlParameter("@MaKH", MaKhachHang),
                    new SqlParameter("@NgaySuDung", dtpNgayDangKy.Value.Date),
                    new SqlParameter("@GhiChu", "Thanh toán qua ứng dụng"),
                    tvpParam,
                    new SqlParameter("@PhuongThucTT", "Tiền mặt")
                );

                MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. Reset giao diện
                dtChiTietDV.Clear();
                rtbChiTietDonHang.Clear();
                txtTongTien.Text = "";
                txtTongTienSauKM.Text = "";

                // Tải lại lịch sử để thấy phiếu vừa tạo
                LoadLichSuDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoiThanhToan_Click(object sender, EventArgs e)
        {
            // 1.Xóa dữ liệu trong bảng tạm
            if (dtChiTietDV != null)
            {
                dtChiTietDV.Clear();
            }

            // 2. Xóa hiển thị trên RichTextBox
            rtbChiTietDonHang.Clear();

            // 3. Reset các ô tổng tiền
            txtTongTien.Text = "0 VNĐ";
            txtTongTienSauKM.Text = "0 VNĐ";

            // 4. Reset các ô nhập liệu khác
            cboDichVu.SelectedIndex = -1;
            dtpNgayDangKy.Value = DateTime.Now;

            // 5. (Tùy chọn) Thông báo nhẹ hoặc Focus lại vào ô chọn dịch vụ
            cboDichVu.Focus();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // 1. Xóa ô tìm kiếm
            txtTimKiemDV.Text = "";

            // 2. Tải lại danh sách dịch vụ gốc
            LoadDichVu(string.Empty);

            // 3. (Tùy chọn) Xóa các ô nhập liệu khác nếu muốn sạch sẽ
            cboDichVu.SelectedIndex = -1;
            dtpNgayDangKy.Value = DateTime.Now;

            // 4. Cập nhật lại lịch sử (để thấy phiếu mới nhất nếu vừa thêm)
            LoadLichSuDichVu();
        }

        private void btnXemKM_Click(object sender, EventArgs e)
        {
            LoadKhuyenMai();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            this.Close();
            l.Show();
        }

        private void HienThiThongTinKhachHang()
        {
            // 1. Hiển thị Mã KH (đã có sẵn từ lúc đăng nhập)
            txtHienMaKH.Text = this.MaKhachHang;

            // 2. Truy vấn Database để lấy Tên KH (HoTen)
            string query = "SELECT HoTen FROM KhachHang WHERE MaKH = @MaKH";

            try
            {
                object result = DBContext.ExecuteScalar(query, new SqlParameter("@MaKH", this.MaKhachHang));

                if (result != null)
                {
                    txtHienTenKH.Text = result.ToString();
                }
                else
                {
                    txtHienTenKH.Text = "Không tìm thấy tên";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy tên khách hàng: " + ex.Message);
            }
        }
    }
}
