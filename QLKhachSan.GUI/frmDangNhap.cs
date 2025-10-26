using QLKhachSan.BUS; // Gọi lớp BUS
using System.Windows.Forms;

namespace QLKhachSan.GUI
{
    public partial class frmDangNhap : Form
    {
        // 1. Khai báo Service
        TaiKhoanService taiKhoanService = new TaiKhoanService();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // Tùy chọn: Thêm logo (nếu có)
            // try
            // {
            //     // Giả sử bạn có ảnh logo.png trong thư mục chạy
            //     picLogo.Image = Image.FromFile("logo.png");
            // }
            // catch (Exception) { }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // 2. Lấy dữ liệu từ TextBox
            string sdtOrEmail = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text;

            // 3. Kiểm tra dữ liệu rỗng
            if (string.IsNullOrWhiteSpace(sdtOrEmail) || string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ SĐT/Email và Mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Gọi xuống Lớp BUS để kiểm tra
            var nhanVien = taiKhoanService.KiemTraDangNhap(sdtOrEmail, matKhau);

            // 5. Xử lý kết quả
            if (nhanVien != null)
            {
                // Đăng nhập thành công!

                // Gán nhân viên đăng nhập vào biến toàn cục (trong Program.cs)
                Program.NhanVienHienTai = nhanVien;

                MessageBox.Show($"Chào mừng {nhanVien.HoTen}!", "Đăng nhập thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Đóng form đăng nhập
                this.Close();
                // Program.cs sẽ thấy NhanVienHienTai != null và mở frmMain
            }
            else
            {
                // Đăng nhập thất bại
                MessageBox.Show("Sai SĐT/Email hoặc Mật khẩu. Vui lòng thử lại.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Program.NhanVienHienTai = null; // Đảm bảo biến toàn cục là null
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Thoát hoàn toàn ứng dụng
            var result = MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}