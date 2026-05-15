namespace UngDungQLKS
{
    partial class Form_QLThongKe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.labelQUANLINHANVIEN = new System.Windows.Forms.Label();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvVatTu = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.chartLoaiKH = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnDichVu = new System.Windows.Forms.Button();
            this.btnQLKhachHang = new System.Windows.Forms.Button();
            this.btnQLNhanVien = new System.Windows.Forms.Button();
            this.btn_KhoVatTu = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVatTu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLoaiKH)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThu.Location = new System.Drawing.Point(0, 50);
            this.dgvDoanhThu.Margin = new System.Windows.Forms.Padding(4);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.RowHeadersWidth = 51;
            this.dgvDoanhThu.Size = new System.Drawing.Size(320, 289);
            this.dgvDoanhThu.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvDoanhThu);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(323, 127);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(325, 343);
            this.panel1.TabIndex = 144;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(81, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "THỐNG KÊ DOANH THU";
            // 
            // labelQUANLINHANVIEN
            // 
            this.labelQUANLINHANVIEN.AutoSize = true;
            this.labelQUANLINHANVIEN.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQUANLINHANVIEN.ForeColor = System.Drawing.Color.OrangeRed;
            this.labelQUANLINHANVIEN.Location = new System.Drawing.Point(341, 27);
            this.labelQUANLINHANVIEN.Name = "labelQUANLINHANVIEN";
            this.labelQUANLINHANVIEN.Size = new System.Drawing.Size(371, 42);
            this.labelQUANLINHANVIEN.TabIndex = 141;
            this.labelQUANLINHANVIEN.Text = "QUẢN LÍ THỐNG KÊ";
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Location = new System.Drawing.Point(28, 525);
            this.btnDangXuat.Margin = new System.Windows.Forms.Padding(4);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(129, 28);
            this.btnDangXuat.TabIndex = 139;
            this.btnDangXuat.Text = "ĐĂNG XUẤT";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvVatTu);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(713, 362);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(491, 197);
            this.panel2.TabIndex = 146;
            // 
            // dgvVatTu
            // 
            this.dgvVatTu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVatTu.Location = new System.Drawing.Point(4, 50);
            this.dgvVatTu.Margin = new System.Windows.Forms.Padding(4);
            this.dgvVatTu.Name = "dgvVatTu";
            this.dgvVatTu.RowHeadersWidth = 51;
            this.dgvVatTu.Size = new System.Drawing.Size(487, 151);
            this.dgvVatTu.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(52, 15);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 16);
            this.label4.TabIndex = 2;
            this.label4.Text = "THỐNG KÊ  VẬT TƯ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(710, 91);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(240, 16);
            this.label2.TabIndex = 145;
            this.label2.Text = "THỐNG KÊ KHÁCH HÀNG THEO LOẠI";
            // 
            // chartLoaiKH
            // 
            chartArea1.Name = "ChartArea1";
            this.chartLoaiKH.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartLoaiKH.Legends.Add(legend1);
            this.chartLoaiKH.Location = new System.Drawing.Point(713, 127);
            this.chartLoaiKH.Name = "chartLoaiKH";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartLoaiKH.Series.Add(series1);
            this.chartLoaiKH.Size = new System.Drawing.Size(422, 200);
            this.chartLoaiKH.TabIndex = 147;
            this.chartLoaiKH.Text = "chart1";
            // 
            // btnDichVu
            // 
            this.btnDichVu.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnDichVu.Location = new System.Drawing.Point(30, 223);
            this.btnDichVu.Margin = new System.Windows.Forms.Padding(4);
            this.btnDichVu.Name = "btnDichVu";
            this.btnDichVu.Size = new System.Drawing.Size(163, 28);
            this.btnDichVu.TabIndex = 142;
            this.btnDichVu.Text = "DỊCH VỤ";
            this.btnDichVu.UseVisualStyleBackColor = true;
            this.btnDichVu.Click += new System.EventHandler(this.btnDichVu_Click);
            // 
            // btnQLKhachHang
            // 
            this.btnQLKhachHang.Location = new System.Drawing.Point(30, 166);
            this.btnQLKhachHang.Margin = new System.Windows.Forms.Padding(4);
            this.btnQLKhachHang.Name = "btnQLKhachHang";
            this.btnQLKhachHang.Size = new System.Drawing.Size(163, 28);
            this.btnQLKhachHang.TabIndex = 40;
            this.btnQLKhachHang.Text = "KHÁCH HÀNG";
            this.btnQLKhachHang.UseVisualStyleBackColor = true;
            this.btnQLKhachHang.Click += new System.EventHandler(this.btnQLKhachHang_Click);
            // 
            // btnQLNhanVien
            // 
            this.btnQLNhanVien.Location = new System.Drawing.Point(30, 113);
            this.btnQLNhanVien.Margin = new System.Windows.Forms.Padding(4);
            this.btnQLNhanVien.Name = "btnQLNhanVien";
            this.btnQLNhanVien.Size = new System.Drawing.Size(163, 28);
            this.btnQLNhanVien.TabIndex = 38;
            this.btnQLNhanVien.Text = "NHÂN VIÊN";
            this.btnQLNhanVien.UseVisualStyleBackColor = true;
            this.btnQLNhanVien.Click += new System.EventHandler(this.btnQLNhanVien_Click);
            // 
            // btn_KhoVatTu
            // 
            this.btn_KhoVatTu.Location = new System.Drawing.Point(30, 58);
            this.btn_KhoVatTu.Margin = new System.Windows.Forms.Padding(4);
            this.btn_KhoVatTu.Name = "btn_KhoVatTu";
            this.btn_KhoVatTu.Size = new System.Drawing.Size(163, 28);
            this.btn_KhoVatTu.TabIndex = 39;
            this.btn_KhoVatTu.Text = "KHO VẬT TƯ";
            this.btn_KhoVatTu.UseVisualStyleBackColor = true;
            this.btn_KhoVatTu.Click += new System.EventHandler(this.btn_KhoVatTu_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_KhoVatTu);
            this.groupBox1.Controls.Add(this.btnQLNhanVien);
            this.groupBox1.Controls.Add(this.btnQLKhachHang);
            this.groupBox1.Controls.Add(this.btnDichVu);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(28, 133);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(235, 287);
            this.groupBox1.TabIndex = 148;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chuyển hướng sang trang quản li khác";
            // 
            // Form_QLThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1248, 613);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.chartLoaiKH);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.labelQUANLINHANVIEN);
            this.Controls.Add(this.btnDangXuat);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label2);
            this.Name = "Form_QLThongKe";
            this.Text = "Form_QLThongKe";
            this.Load += new System.EventHandler(this.Form_QLThongKe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVatTu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLoaiKH)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelQUANLINHANVIEN;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvVatTu;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLoaiKH;
        private System.Windows.Forms.Button btnDichVu;
        private System.Windows.Forms.Button btnQLKhachHang;
        private System.Windows.Forms.Button btnQLNhanVien;
        private System.Windows.Forms.Button btn_KhoVatTu;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}