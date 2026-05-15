namespace UngDungQLKS
{
    class TaiKhoan
    {
        public string MaUser { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string MaCV { get; set; }

        public TaiKhoan() { }

        public TaiKhoan(string maUser, string tenDangNhap, string matKhau, string maCV)
        {
            MaUser = maUser;
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            MaCV = maCV;
        }
    }
}
