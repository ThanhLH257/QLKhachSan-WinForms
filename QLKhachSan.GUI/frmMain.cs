using System;
using System.Windows.Forms;

namespace QLKhachSan.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // Hàm kiểm tra xem form con đã mở hay chưa
        private Form KiemTraFormDaMo(Type formType)
        {
            foreach (Form form in this.MdiChildren)
            {
                if (form.GetType() == formType)
                {
                    return form;
                }
            }
            return null;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // 1. Kiểm tra an toàn (dù đã đăng nhập)
            if (Program.NhanVienHienTai == null)
            {
                MessageBox.Show("Lỗi: Không tìm thấy thông tin đăng nhập. Ứng dụng sẽ thoát.", "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            // 2. Cập nhật tiêu đề form
            this.Text = $"Quản Lý Khách Sạn - Chào mừng {Program.NhanVienHienTai.HoTen} ({Program.NhanVienHienTai.MaChucVu})";

            // 3. Logic Phân Quyền
            // Ẩn hết menu chức năng trước
            quanLyToolStripMenuItem.Visible = false;
            leTanToolStripMenuItem.Visible = false;

            // Kiểm tra mã chức vụ (Giả sử 'QL' là Quản lý, 'LT' là Lễ tân)
            if (Program.NhanVienHienTai.MaChucVu == "QL")
            {
                // Quản lý được thấy cả 2
                quanLyToolStripMenuItem.Visible = true;
                leTanToolStripMenuItem.Visible = true;
            }
            else if (Program.NhanVienHienTai.MaChucVu == "LT")
            {
                // Lễ tân chỉ thấy Lễ tân
                leTanToolStripMenuItem.Visible = true;
            }
        }

        // --- Sự kiện click các menu ---

        private void quanLyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem form đã mở chưa
            Form existingForm = KiemTraFormDaMo(typeof(frmQuanLy));
            if (existingForm != null)
            {
                existingForm.Activate(); // Nếu đã mở, active nó lên
            }
            else
            {
                // Nếu chưa mở, tạo mới và mở ra
                frmQuanLy f = new frmQuanLy();
                f.MdiParent = this; // Set form này (frmMain) là form cha
                f.Show();
            }
        }

        private void leTanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form existingForm = KiemTraFormDaMo(typeof(frmLeTan));
            if (existingForm != null)
            {
                existingForm.Activate();
            }
            else
            {
                frmLeTan f = new frmLeTan();
                f.MdiParent = this;
                f.Show();
            }
        }

        private void dangXuatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Set biến toàn cục về null
                Program.NhanVienHienTai = null;
                // Đóng form Main, vòng lặp trong Program.cs sẽ chạy lại và mở frmDangNhap
                this.Close();
            }
        }

        private void thoatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Thoát hoàn toàn ứng dụng
                Application.Exit();
            }
        }
    }
}