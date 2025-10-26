using Microsoft.VisualBasic;
using QLKhachSan.BUS;
using QLKhachSan.DAL.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Data;
using System.Diagnostics; // Để mở file PDF sau khi tạo
using System.Linq;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QLKhachSan.GUI
{
    public partial class frmLeTan : Form
    {
        // ... (Các Service đã khai báo) ...
        EmailService emailService = new EmailService(); // Thêm Service gửi email

        // Biến tạm cho xác nhận đặt phòng
        private string emailKhachDatPhong = null;
        private string tenKhachDatPhongTam = null;
        private string tenPhongDatTam = null;
        private DateTime ngayCheckInTam;
        private int soNgayThueTam;

        // Biến tạm cho gửi hóa đơn
        private string emailKhachHoaDon = null;
        // Khai báo tất cả các Service cần dùng
        KhachHangService khachHangService = new KhachHangService();
        PhongService phongService = new PhongService();
        LoaiPhongService loaiPhongService = new LoaiPhongService();
        PhieuThueService phieuThueService = new PhieuThueService();
        DichVuService dichVuService = new DichVuService();
        SuDungDichVuService suDungDichVuService = new SuDungDichVuService();
        HoaDonService hoaDonService = new HoaDonService();

        // Biến tạm để lưu mã phiếu thuê đang chọn (dùng cho tab Hóa đơn)
        private int maPhieuThueDangChon = -1;

        public frmLeTan()
        {
            InitializeComponent();
        }

        private void frmLeTan_Load(object sender, EventArgs e)
        {
            // Khi form load, chỉ tải tab đầu tiên (Đặt phòng)
            LoadTabDatPhong();
        }

        // Sự kiện này dùng để tải dữ liệu cho tab khi người dùng click vào
        private void tabControlLeTan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlLeTan.SelectedTab == tpDatPhong)
            {
                LoadTabDatPhong();
            }
            else if (tabControlLeTan.SelectedTab == tpKhachHang)
            {
                LoadTabKhachHang();
            }
            else if (tabControlLeTan.SelectedTab == tpDatDichVu)
            {
                LoadTabDatDichVu();
            }
            else if (tabControlLeTan.SelectedTab == tpHoaDon)
            {
                LoadTabHoaDon();
            }
        }

        #region ================== TAB 1: ĐẶT PHÒNG ==================

        // Hàm tải dữ liệu cho Tab Đặt Phòng
        private void LoadTabDatPhong()
        {
            // 1. Tải ComboBox Khách hàng
            cboMaKhachDatPhong.DataSource = khachHangService.GetTatCaKhachHang();
            cboMaKhachDatPhong.DisplayMember = "HoTen";
            cboMaKhachDatPhong.ValueMember = "MaKh";

            // 2. Tải DataGridView Phòng Trống
            LoadDgvPhongTrong();

            // 3. Làm mới các ô nhập liệu
            LamMoiDatPhongControls();
        }

        private void LoadDgvPhongTrong()
        {
            dgvPhongTrong.DataSource = phongService.GetTatCaPhong()
                .Where(p => p.TrangThai.ToLower() == "trống")
                .Select(p => new
                {
                    p.MaPhong,
                    p.TenPhong,
                    TenLoaiPhong = p.MaLoaiPhongNavigation.TenLoaiPhong,
                    p.TrangThai,
                    DonGia = p.MaLoaiPhongNavigation.DonGia
                }).ToList();
        }

        // Hàm làm mới các control
        private void LamMoiDatPhongControls()
        {
            cboMaKhachDatPhong.SelectedIndex = -1;
            txtTenKhachDatPhong.Text = "";
            txtMaPhongDat.Text = "";
            txtLoaiPhongDat.Text = "";
            txtTrangThaiDat.Text = "";
            txtDonGiaDat.Text = "";
            dtpNgayNhanPhong.Value = DateTime.Now;
            txtSoNgayThue.Text = "1";
            btnGuiXacNhan.Enabled = false; // <-- Thêm dòng này
            emailKhachDatPhong = null; // Reset biến tạm
        }

        // Sự kiện khi chọn 1 khách hàng trong ComboBox
        private void cboMaKhachDatPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaKhachDatPhong.SelectedItem is Khachhang kh)
            {
                txtTenKhachDatPhong.Text = kh.HoTen;
            }
        }

        // Sự kiện khi click chọn 1 phòng trống trong Grid
        private void dgvPhongTrong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhongTrong.Rows[e.RowIndex];
                txtMaPhongDat.Text = row.Cells["MaPhong"].Value.ToString();
                txtLoaiPhongDat.Text = row.Cells["TenLoaiPhong"].Value.ToString();
                txtTrangThaiDat.Text = row.Cells["TrangThai"].Value.ToString();
                txtDonGiaDat.Text = row.Cells["DonGia"].Value.ToString();
            }
        }

        // Nút Đăng Ký (Check-in)
        private void btnDangKyDatPhong_Click(object sender, EventArgs e)
        {
            // Tắt nút gửi xác nhận trước khi xử lý
            btnGuiXacNhan.Enabled = false;
            emailKhachDatPhong = null; // Reset email tạm

            try
            {
                // 1. Thu thập dữ liệu
                string maKH = cboMaKhachDatPhong.SelectedValue?.ToString();
                string maPhong = txtMaPhongDat.Text;
                // Kiểm tra an toàn Program.NhanVienHienTai
                if (Program.NhanVienHienTai == null)
                {
                    MessageBox.Show("Lỗi: Không có thông tin nhân viên đăng nhập.", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string maNV = Program.NhanVienHienTai.MaNv;
                int soNgayThue;
                DateTime ngayNhan = dtpNgayNhanPhong.Value; // Lấy ngày nhận phòng

                // 2. Kiểm tra (Validate)
                if (string.IsNullOrEmpty(maKH))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(maPhong))
                {
                    MessageBox.Show("Vui lòng chọn phòng trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtSoNgayThue.Text, out soNgayThue) || soNgayThue <= 0)
                {
                    MessageBox.Show("Số ngày thuê phải là số nguyên dương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy thông tin khách hàng để kiểm tra Email và lấy tên phòng
                var khachHang = khachHangService.GetKhachHangById(maKH);
                var phongDaChon = phongService.GetPhongById(maPhong); // Cần thêm hàm GetPhongById vào PhongService

                if (khachHang == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin khách hàng đã chọn.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (phongDaChon == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin phòng đã chọn.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                // 3. Gọi BUS để đặt phòng (Truyền cả ngày nhận phòng vào nếu cần)
                // Giả sử hàm DatPhong chỉ cần thông tin cơ bản
                phieuThueService.DatPhong(maKH, maPhong, maNV, soNgayThue);

                // 4. Thông báo thành công
                MessageBox.Show($"Check-in phòng {phongDaChon.TenPhong} cho khách {khachHang.HoTen} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // --- 5. Xử lý nút Gửi Xác Nhận ---
                emailKhachDatPhong = khachHang.Email; // Lưu email khách
                if (!string.IsNullOrWhiteSpace(emailKhachDatPhong))
                {
                    // Lưu các thông tin cần để gửi email
                    tenKhachDatPhongTam = khachHang.HoTen;
                    tenPhongDatTam = phongDaChon.TenPhong; // Lấy tên phòng từ đối tượng phòng
                    ngayCheckInTam = ngayNhan; // Sử dụng ngày nhận đã lấy
                    soNgayThueTam = soNgayThue;

                    btnGuiXacNhan.Enabled = true; // Bật nút nếu có email
                }
                // Nếu không có email, nút vẫn bị tắt (đã set ở đầu hàm)
                // -----------------------------

                LoadDgvPhongTrong(); // Tải lại danh sách phòng trống

                // KHÔNG gọi LamMoiDatPhongControls() ngay lập tức ở đây
                // Để người dùng có thể nhìn thấy thông tin và nhấn nút Gửi Xác Nhận
                // Việc làm mới sẽ được thực hiện trong btnGuiXacNhan_Click hoặc btnLamMoiDatPhong_Click
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi đặt phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnGuiXacNhan.Enabled = false; // Đảm bảo nút tắt nếu có lỗi
            }
        }

        private void btnLamMoiDatPhong_Click(object sender, EventArgs e)
        {
            LamMoiDatPhongControls();
        }

        #endregion

        #region ================== TAB 2: KHÁCH HÀNG ==================

        private void LoadTabKhachHang()
        {
            LoadDgvKhachHang();
            LamMoiKhachHangControls();
        }

        private void LoadDgvKhachHang()
        {
            string tuKhoa = txtTimKiemKH.Text.Trim().ToLower();
            var dsKhachHang = khachHangService.GetTatCaKhachHang();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                dsKhachHang = dsKhachHang.Where(kh =>
                    kh.MaKh.ToLower().Contains(tuKhoa) ||
                    kh.HoTen.ToLower().Contains(tuKhoa) ||
                    kh.Cmnd.Contains(tuKhoa) ||
                    kh.Sdt.Contains(tuKhoa) ||
                    (kh.Email != null && kh.Email.ToLower().Contains(tuKhoa)) // Thêm tìm kiếm Email
                ).ToList();
            }

            // Chọn các cột cần hiển thị, bao gồm cả Email
            dgvKhachHang.DataSource = dsKhachHang.Select(kh => new
            {
                kh.MaKh,
                kh.HoTen,
                kh.Cmnd,
                kh.Sdt,
                kh.GioiTinh,
                kh.NamSinh,
                kh.Email // Thêm Email vào đây
                         // Không cần chọn Phieuthues
            }).ToList();

            // Tùy chỉnh hiển thị cột sau khi gán DataSource
            if (dgvKhachHang.Columns.Contains("Phieuthues")) // Kiểm tra nếu cột tự động tạo ra
            {
                dgvKhachHang.Columns["Phieuthues"].Visible = false; // Ẩn cột Navigation Property
            }
            // Có thể thêm định dạng cột Email nếu muốn
            // if (dgvKhachHang.Columns.Contains("Email"))
            // {
            //     dgvKhachHang.Columns["Email"].HeaderText = "Địa chỉ Email";
            // }
        }

        private void LamMoiKhachHangControls()
        {
            txtMaKH.Text = "";
            txtHoTenKH.Text = "";
            txtCmndKH.Text = "";
            txtSdtKH.Text = "";
            txtEmailKH.Text = ""; // <-- Thêm dòng này
            txtNamSinhKH.Text = "";
            radNam.Checked = true;
            txtMaKH.Enabled = true;
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells["MaKh"].Value.ToString();
                txtHoTenKH.Text = row.Cells["HoTen"].Value.ToString();
                txtCmndKH.Text = row.Cells["Cmnd"].Value.ToString();
                txtSdtKH.Text = row.Cells["Sdt"].Value?.ToString();
                txtEmailKH.Text = row.Cells["Email"].Value?.ToString(); // <-- Thêm dòng này
                txtNamSinhKH.Text = row.Cells["NamSinh"].Value?.ToString();
                radNam.Checked = row.Cells["GioiTinh"].Value.ToString() == "Nam";
                radNu.Checked = row.Cells["GioiTinh"].Value.ToString() == "Nữ";

                txtMaKH.Enabled = false;
            }
        }

        private void btnThemKH_Click(object sender, EventArgs e)
        {
            try
            {
                Khachhang kh = new Khachhang
                {
                    MaKh = txtMaKH.Text,
                    HoTen = txtHoTenKH.Text,
                    Cmnd = txtCmndKH.Text,
                    Sdt = txtSdtKH.Text,
                    Email = txtEmailKH.Text, // <-- Thêm dòng này
                    NamSinh = int.TryParse(txtNamSinhKH.Text, out int namSinh) ? namSinh : (int?)null,
                    GioiTinh = radNam.Checked ? "Nam" : "Nữ"
                };

                // Validate (Email không bắt buộc)
                if (string.IsNullOrWhiteSpace(kh.MaKh) || string.IsNullOrWhiteSpace(kh.HoTen) || string.IsNullOrWhiteSpace(kh.Cmnd))
                {
                    MessageBox.Show("Mã khách, Họ tên và CMND là bắt buộc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                khachHangService.ThemKhachHang(kh);
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDgvKhachHang();
                LamMoiKhachHangControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaKH_Click(object sender, EventArgs e)
        {
            try
            {
                if (!txtMaKH.Enabled) // Đảm bảo đã chọn 1 khách
                {
                    // Lấy khách hàng hiện tại từ DB để cập nhật
                    var kh = khachHangService.GetKhachHangById(txtMaKH.Text);
                    if (kh == null)
                    {
                        MessageBox.Show("Không tìm thấy khách hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Cập nhật thông tin từ form
                    kh.HoTen = txtHoTenKH.Text;
                    kh.Cmnd = txtCmndKH.Text;
                    kh.Sdt = txtSdtKH.Text;
                    kh.Email = txtEmailKH.Text; // <-- Thêm dòng này
                    kh.NamSinh = int.TryParse(txtNamSinhKH.Text, out int namSinh) ? namSinh : (int?)null;
                    kh.GioiTinh = radNam.Checked ? "Nam" : "Nữ";

                    khachHangService.SuaKhachHang(kh);
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDgvKhachHang();
                    LamMoiKhachHangControls();
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một khách hàng từ danh sách để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaKH_Click(object sender, EventArgs e)
        {
            if (!txtMaKH.Enabled && !string.IsNullOrEmpty(txtMaKH.Text))
            {
                if (MessageBox.Show($"Bạn có chắc muốn xóa khách hàng '{txtHoTenKH.Text}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        khachHangService.XoaKhachHang(txtMaKH.Text);
                        MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDgvKhachHang();
                        LamMoiKhachHangControls();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một khách hàng từ danh sách để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoiKH_Click(object sender, EventArgs e)
        {
            LamMoiKhachHangControls();
        }

        // Sự kiện tìm kiếm
        private void txtTimKiemKH_TextChanged(object sender, EventArgs e)
        {
            LoadDgvKhachHang();
        }

        #endregion

        #region ================== TAB 3: ĐẶT DỊCH VỤ ==================

        private void LoadTabDatDichVu()
        {
            // 1. Tải danh sách dịch vụ có sẵn
            dgvDanhSachDichVu.DataSource = dichVuService.GetTatCaDichVu();

            // 2. Tải ComboBox khách hàng đang check-in (phiếu thuê)
            var dsPhieuThue = phieuThueService.GetPhieuThueDangO();
            cboPhieuThueDatDV.DataSource = dsPhieuThue
                .Select(p => new
                {
                    p.MaPhieuThue,
                    HienThi = $"{p.MaKhNavigation.HoTen} (Phòng: {p.MaPhong})"
                }).ToList();

            cboPhieuThueDatDV.DisplayMember = "HienThi";
            cboPhieuThueDatDV.ValueMember = "MaPhieuThue";

            // 3. Làm mới
            LamMoiDatDichVuControls();
        }

        private void LamMoiDatDichVuControls()
        {
            cboPhieuThueDatDV.SelectedIndex = -1;
            txtTenKhachDatDV.Text = "";
            txtMaDichVuDat.Text = "";
            txtTenDichVuDat.Text = "";
            txtDonViThucHienDV.Text = "";
            txtDonGiaDV.Text = "";
            txtDonViTinhDV.Text = "";
            numSoLuongDV.Value = 1;
        }

        // Khi chọn 1 khách hàng đang ở
        private void cboPhieuThueDatDV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhieuThueDatDV.SelectedItem != null)
            {
                txtTenKhachDatDV.Text = cboPhieuThueDatDV.Text.Split('(')[0].Trim();
            }
        }

        // Khi chọn 1 dịch vụ trong danh sách
        private void dgvDanhSachDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSachDichVu.Rows[e.RowIndex];
                txtMaDichVuDat.Text = row.Cells["MaDv"].Value.ToString();
                txtTenDichVuDat.Text = row.Cells["TenDv"].Value.ToString();

                // SỬA Ở ĐÂY: Thêm .Value trước ?.ToString()
                txtDonViThucHienDV.Text = row.Cells["DonViThucHien"].Value?.ToString();

                txtDonGiaDV.Text = row.Cells["DonGia"].Value.ToString();

                // SỬA Ở ĐÂY: Thêm .Value trước ?.ToString()
                txtDonViTinhDV.Text = row.Cells["DonViTinh"].Value?.ToString();
            }
        }

        // Nút Đăng ký Dịch vụ
        private void btnDangKyDV_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validate
                if (cboPhieuThueDatDV.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng đang check-in.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(txtMaDichVuDat.Text))
                {
                    MessageBox.Show("Vui lòng chọn một dịch vụ từ danh sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Thu thập
                int maPhieuThue = (int)cboPhieuThueDatDV.SelectedValue;
                string maDV = txtMaDichVuDat.Text;
                int soLuong = (int)numSoLuongDV.Value;

                // 3. Gọi BUS
                suDungDichVuService.ThemDichVuVaoPhieuThue(maPhieuThue, maDV, soLuong);

                // 4. Thông báo
                MessageBox.Show($"Đã thêm {soLuong} {txtTenDichVuDat.Text} cho khách {txtTenKhachDatDV.Text}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiDatDichVuControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng ký dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoiDV_Click(object sender, EventArgs e)
        {
            LamMoiDatDichVuControls();
        }

        #endregion

        #region ================== TAB 4: HÓA ĐƠN ==================

        private void LoadTabHoaDon()
        {
            // 1. Set mặc định ComboBox
            cboLocTrangThaiHD.SelectedIndex = 0; // "Chưa thanh toán"
            cboPhuongThucTT.SelectedIndex = 0; // "Tiền mặt"

            // 2. Tải danh sách phiếu thuê cần thanh toán
            LoadDgvHoaDon();

            // 3. Làm mới
            LamMoiHoaDonControls();
        }

        private void LoadDgvHoaDon()
        {
            string trangThai = cboLocTrangThaiHD.SelectedIndex == 0 ? "Đã check-in" : "Đã check-out";

            dgvDanhSachHoaDon.DataSource = phieuThueService.GetPhieuThueTheoTrangThai(trangThai)
                .Select(p => new
                {
                    p.MaPhieuThue,
                    p.MaKh,
                    TenKH = p.MaKhNavigation.HoTen,
                    p.MaPhong,
                    p.NgayCheckIn,
                    p.TrangThaiPhieu
                }).ToList();
        }

        private void LamMoiHoaDonControls()
        {
            maPhieuThueDangChon = -1;
            txtLocMaKhachHD.Text = "";
            txtLocMaPhongHD.Text = "";
            txtTongThanhToan.Text = "0";
            dgvChiTietPhong.DataSource = null;
            dgvChiTietDichVu.DataSource = null;
            btnThanhToan.Enabled = false;
            btnInHoaDon.Enabled = false;
            btnGuiEmailHD.Enabled = false; // <-- Thêm dòng này
            emailKhachHoaDon = null; // Reset biến tạm
        }

        // Sự kiện lọc
        private void cboLocTrangThaiHD_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDgvHoaDon();
        }

        // Sự kiện click vào 1 phiếu thuê
        private void dgvDanhSachHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Reset trạng thái nút và email trước khi xử lý
            btnThanhToan.Enabled = false;
            btnInHoaDon.Enabled = false;
            btnGuiEmailHD.Enabled = false;
            emailKhachHoaDon = null;
            maPhieuThueDangChon = -1; // Reset mã phiếu thuê

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSachHoaDon.Rows[e.RowIndex];
                if (row.Cells["MaPhieuThue"].Value == null) return; // Thoát nếu ô Mã Phiếu Thuê rỗng

                maPhieuThueDangChon = (int)row.Cells["MaPhieuThue"].Value;
                string trangThai = row.Cells["TrangThaiPhieu"].Value.ToString().Trim().ToLower();
                string maKH = row.Cells["MaKh"].Value.ToString(); // Lấy mã KH để kiểm tra email

                try
                {
                    // --- Lấy và hiển thị chi tiết phòng ---
                    var chiTietPhong = hoaDonService.GetChiTietTienPhong(maPhieuThueDangChon);
                    if (chiTietPhong != null)
                    {
                        dgvChiTietPhong.DataSource = new List<object> { chiTietPhong };
                    }
                    else
                    {
                        dgvChiTietPhong.DataSource = null;
                        // Không nên hiện MessageBox ở đây vì có thể làm phiền khi chỉ click xem
                        // Chỉ cần đảm bảo các bước sau không bị lỗi
                    }

                    // --- Lấy và hiển thị chi tiết dịch vụ ---
                    var chiTietDV = hoaDonService.GetChiTietDichVu(maPhieuThueDangChon);
                    dgvChiTietDichVu.DataSource = chiTietDV.Select(dv => new
                    {
                        dv.MaDv,
                        TenDV = dv.MaDvNavigation.TenDv,
                        dv.SoLuong,
                        ThanhTien = dv.ThanhTien // Đảm bảo thuộc tính là ThanhTien (T hoa)
                    }).ToList();

                    // --- Tính tổng tiền (Sử dụng Reflection) ---
                    decimal tongTienPhong = 0;
                    decimal tongTienDV = 0;

                    // Lấy tiền phòng bằng Reflection
                    if (chiTietPhong != null)
                    {
                        var thanhTienProp = chiTietPhong.GetType().GetProperty("ThanhTien");
                        if (thanhTienProp != null)
                        {
                            object? value = thanhTienProp.GetValue(chiTietPhong, null);
                            if (value is decimal)
                            {
                                tongTienPhong = (decimal)value;
                            }
                            // Không hiện lỗi nếu kiểu sai, chỉ không cộng tiền
                        }
                        // Không hiện lỗi nếu thiếu thuộc tính
                    }

                    // Lấy tổng tiền dịch vụ
                    tongTienDV = chiTietDV.Sum(dv => dv.ThanhTien);

                    // Tính tổng thanh toán
                    decimal tongThanhToan = tongTienPhong + tongTienDV;
                    txtTongThanhToan.Text = tongThanhToan.ToString("N0");

                    // --- KÍCH HOẠT CÁC NÚT ---
                    btnThanhToan.Enabled = (trangThai == "đã check-in");
                    btnInHoaDon.Enabled = (trangThai == "đã check-out");

                    // --- Xử lý nút Gửi Email HĐ ---
                    if (trangThai == "đã check-out") // Chỉ bật khi đã thanh toán
                    {
                        var khachHang = khachHangService.GetKhachHangById(maKH);
                        if (khachHang != null && !string.IsNullOrWhiteSpace(khachHang.Email))
                        {
                            emailKhachHoaDon = khachHang.Email; // Lưu email để dùng khi nhấn nút
                            btnGuiEmailHD.Enabled = true; // Bật nút nếu có email
                        }
                    }
                    // Nếu không đủ điều kiện, nút btnGuiEmailHD vẫn là false (đã set ở đầu hàm)

                }
                catch (Exception ex)
                {
                    // Chỉ hiển thị lỗi nếu thực sự cần thiết, tránh làm phiền khi chỉ click xem
                    MessageBox.Show("Lỗi khi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // Reset lại giao diện nếu có lỗi nghiêm trọng
                    LamMoiHoaDonControls();
                }
            }
            else // Nếu click vào header hoặc vùng trống
            {
                LamMoiHoaDonControls(); // Reset khi không chọn dòng nào hợp lệ
            }
        }

        // Nút Thanh Toán
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (maPhieuThueDangChon == -1)
            {
                MessageBox.Show("Vui lòng chọn một phiếu thuê để thanh toán.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn thanh toán hóa đơn cho phiếu thuê {maPhieuThueDangChon}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                // --- Lấy lại chi tiết phòng và dịch vụ để tính toán ---
                var chiTietPhong = hoaDonService.GetChiTietTienPhong(maPhieuThueDangChon);
                var chiTietDV = hoaDonService.GetChiTietDichVu(maPhieuThueDangChon);

                // --- Tính tổng tiền phòng (Sử dụng Reflection - Sửa lỗi tại đây) ---
                decimal tongTienPhong = 0;
                if (chiTietPhong != null)
                {
                    var thanhTienProp = chiTietPhong.GetType().GetProperty("ThanhTien");
                    if (thanhTienProp != null)
                    {
                        object? value = thanhTienProp.GetValue(chiTietPhong, null);
                        if (value is decimal)
                        {
                            tongTienPhong = (decimal)value;
                        }
                        else
                        {
                            // Ném lỗi nếu kiểu dữ liệu không đúng, ngăn việc tạo hóa đơn sai
                            throw new InvalidCastException("Kiểu dữ liệu của 'ThanhTien' trong chi tiết phòng không phải là decimal.");
                        }
                    }
                    else
                    {
                        // Ném lỗi nếu thuộc tính không tồn tại
                        throw new MissingMemberException("Đối tượng chi tiết phòng không có thuộc tính 'ThanhTien'.");
                    }
                }
                else
                {
                    throw new Exception("Không thể lấy lại chi tiết tiền phòng để thanh toán.");
                }


                // --- Tính tổng tiền dịch vụ ---
                decimal tongTienDV = chiTietDV.Sum(dv => dv.ThanhTien); // Đảm bảo thuộc tính là ThanhTien (T hoa)

                // --- Tính tổng thanh toán ---
                decimal tongThanhToan = tongTienPhong + tongTienDV;

                // --- Tạo đối tượng Hoadon ---
                Hoadon hd = new Hoadon
                {
                    MaPhieuThue = maPhieuThueDangChon,
                    MaNvlapHd = Program.NhanVienHienTai.MaNv, // Lấy mã NV đang đăng nhập
                    NgayLapHd = DateTime.Now,
                    TongTienPhong = tongTienPhong,
                    TongTienDichVu = tongTienDV,
                    GiamGia = 0, // Tạm thời chưa có giảm giá
                    TongThanhToan = tongThanhToan,
                    PhuongThucThanhToan = cboPhuongThucTT.Text,
                    TrangThai = "Đã thanh toán"
                };

                // --- Gọi BUS để lưu hóa đơn và cập nhật trạng thái ---
                hoaDonService.LapHoaDon(hd);

                // --- Thông báo và làm mới ---
                MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTabHoaDon(); // Tải lại dữ liệu tab Hóa đơn
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực hiện thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Không cần LamMoiHoaDonControls() ở đây vì LoadTabHoaDon() đã bao gồm làm mới
            }
        }

        private void btnLamMoiHD_Click(object sender, EventArgs e)
        {
            LoadTabHoaDon();
        }

        #endregion

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (maPhieuThueDangChon == -1)
            {
                // === SỬA LỖI 1 ===
                MessageBox.Show("Vui lòng chọn một hóa đơn đã thanh toán để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // --- 1. Lấy tất cả dữ liệu cần thiết cho hóa đơn ---
                var hoaDon = hoaDonService.GetHoaDonByPhieuThue(maPhieuThueDangChon);
                var phieuThue = phieuThueService.GetPhieuThueById(maPhieuThueDangChon);
                var chiTietDV = hoaDonService.GetChiTietDichVu(maPhieuThueDangChon);
                var chiTietPhong = hoaDonService.GetChiTietTienPhong(maPhieuThueDangChon); // Object kiểu ẩn danh

                if (hoaDon == null || phieuThue == null || phieuThue.MaKhNavigation == null)
                {
                    // === SỬA LỖI 2 ===
                    MessageBox.Show("Không tìm thấy đủ thông tin để xuất hóa đơn.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var khachHang = phieuThue.MaKhNavigation; // Gán lại cho dễ dùng

                // --- 2. Cấu hình QuestPDF ---
                QuestPDF.Settings.License = LicenseType.Community; // Giấy phép miễn phí

                // --- 3. Thiết kế cấu trúc file PDF ---
                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        // ... (Phần cấu hình trang, header, content giữ nguyên như trước) ...
                        // --- Cấu hình trang ---
                        page.Size(PageSizes.A4);
                        page.Margin(40); // Lề
                        page.DefaultTextStyle(ts => ts.FontSize(10).FontFamily(Fonts.Calibri)); // Font chữ

                        // --- Header ---
                        page.Header()
                            .Column(col =>
                            {
                                col.Item().AlignCenter().Text("KHÁCH SẠN [WIT]").Bold().FontSize(14);
                                col.Item().AlignCenter().Text("[Địa chỉ khách sạn]").FontSize(9);
                                col.Item().AlignCenter().Text($"[Số điện thoại] - [Website/Email]").FontSize(9);
                                col.Item().PaddingVertical(15).AlignCenter().Text($"HÓA ĐƠN THANH TOÁN (BILL)").SemiBold().FontSize(16);

                                col.Item().Grid(grid =>
                                {
                                    grid.Columns(2); // Chia 2 cột
                                    grid.Item(1).AlignLeft().Text($"Số HĐ: {hoaDon.MaHoaDon}");
                                    grid.Item(1).AlignLeft().Text($"Ngày lập: {hoaDon.NgayLapHd:dd/MM/yyyy HH:mm}");
                                    grid.Item(1).AlignLeft().Text($"Nhân viên: {hoaDon.MaNvlapHdNavigation?.HoTen ?? hoaDon.MaNvlapHd}");

                                    grid.Item(2).AlignRight().Text($"Khách hàng: {khachHang.HoTen}");
                                    grid.Item(2).AlignRight().Text($"CMND: {khachHang.Cmnd}");
                                    grid.Item(2).AlignRight().Text($"SĐT: {khachHang.Sdt}");
                                });
                                col.Item().PaddingBottom(10).BorderBottom(1).BorderColor(Colors.Grey.Lighten1); // Đường kẻ ngang
                            });

                        // --- Content ---
                        page.Content()
                        .PaddingVertical(10)
                        .Column(col =>
                        {
                            col.Item().Text("Chi tiết tiền phòng:").SemiBold();

                            // --- SỬA LỖI TRUY CẬP THUỘC TÍNH BẰNG REFLECTION ---
                            decimal donGiaPhong = 0;
                            int soLuongNgay = 0;
                            decimal thanhTienPhong = 0;
                            string tenMucPhong = "- Thông tin tiền phòng không xác định"; // Giá trị mặc định nếu lỗi

                            // Lấy thông tin phòng bằng Reflection
                            if (chiTietPhong != null)
                            {
                                try
                                {
                                    var tenMucProp = chiTietPhong.GetType().GetProperty("TenMuc");
                                    var donGiaProp = chiTietPhong.GetType().GetProperty("DonGia");
                                    var soLuongProp = chiTietPhong.GetType().GetProperty("SoLuong");
                                    var thanhTienProp = chiTietPhong.GetType().GetProperty("ThanhTien");

                                    if (tenMucProp != null && donGiaProp != null && soLuongProp != null && thanhTienProp != null)
                                    {
                                        tenMucPhong = tenMucProp.GetValue(chiTietPhong)?.ToString() ?? tenMucPhong; // Lấy TenMuc
                                        donGiaPhong = (decimal)(donGiaProp.GetValue(chiTietPhong) ?? 0m); // Lấy DonGia
                                        soLuongNgay = (int)(soLuongProp.GetValue(chiTietPhong) ?? 0);     // Lấy SoLuong (ngày)
                                        thanhTienPhong = (decimal)(thanhTienProp.GetValue(chiTietPhong) ?? 0m); // Lấy ThanhTien
                                    }
                                    else
                                    {
                                        // Log hoặc thông báo lỗi nếu thiếu thuộc tính
                                        col.Item().Text("Lỗi: Cấu trúc dữ liệu chi tiết phòng không đúng.").FontColor(Colors.Red.Medium);
                                    }
                                }
                                catch (Exception reflectEx)
                                {
                                    col.Item().Text($"Lỗi khi đọc chi tiết phòng: {reflectEx.Message}").FontColor(Colors.Red.Medium);
                                }
                            }
                            else
                            {
                                col.Item().Text("Lỗi: Không lấy được chi tiết tiền phòng.").FontColor(Colors.Red.Medium);
                            }

                            // Hiển thị thông tin phòng đã lấy được
                            col.Item().Text($"- Phòng {phieuThue.MaPhong} ({tenMucPhong}): {donGiaPhong:N0} VND x {soLuongNgay} ngày = {thanhTienPhong:N0} VND");
                            col.Item().Text($"  (Check-in: {phieuThue.NgayCheckIn:dd/MM/yyyy HH:mm} - Check-out: {phieuThue.NgayCheckOutThucTe:dd/MM/yyyy HH:mm})");


                            col.Item().PaddingVertical(5); // Khoảng cách

                            col.Item().Text("Chi tiết dịch vụ sử dụng:").SemiBold();
                            if (!chiTietDV.Any())
                            {
                                col.Item().Text("- Không sử dụng dịch vụ.");
                            }
                            else
                            {
                                // Bảng chi tiết dịch vụ (Giữ nguyên)
                                col.Item().Table(table =>
                                {
                                    // ... Code bảng dịch vụ giữ nguyên ...
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(3); // Tên DV
                                        columns.ConstantColumn(60);  // Ngày SD
                                        columns.ConstantColumn(40);  // SL
                                        columns.ConstantColumn(80);  // Đơn giá
                                        columns.ConstantColumn(90);  // Thành tiền
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Text("Tên dịch vụ").SemiBold();
                                        header.Cell().AlignCenter().Text("Ngày SD").SemiBold();
                                        header.Cell().AlignCenter().Text("SL").SemiBold();
                                        header.Cell().AlignRight().Text("Đơn giá").SemiBold();
                                        header.Cell().AlignRight().Text("Thành tiền").SemiBold();
                                    });

                                    foreach (var dv in chiTietDV)
                                    {
                                        table.Cell().Text(dv.MaDvNavigation.TenDv);
                                        table.Cell().AlignCenter().Text($"{dv.NgaySuDung:dd/MM}");
                                        table.Cell().AlignCenter().Text(dv.SoLuong.ToString());
                                        table.Cell().AlignRight().Text($"{dv.MaDvNavigation.DonGia:N0}");
                                        table.Cell().AlignRight().Text($"{dv.ThanhTien:N0}");
                                    }
                                });
                            }

                            // ... (Phần tổng cộng và footer giữ nguyên) ...
                            col.Item().PaddingVertical(10);
                            col.Item().BorderTop(1).BorderColor(Colors.Grey.Lighten1);

                            col.Item().Grid(grid =>
                            {
                                grid.Columns(2);
                                grid.Item(1).AlignRight().Text("Tổng tiền phòng:");
                                grid.Item(1).AlignRight().Text($"{hoaDon.TongTienPhong:N0} VND"); // Vẫn dùng giá trị từ hóa đơn cho phần tổng

                                grid.Item(1).AlignRight().Text("Tổng tiền dịch vụ:");
                                grid.Item(1).AlignRight().Text($"{hoaDon.TongTienDichVu:N0} VND");

                                grid.Item(1).AlignRight().Text("Giảm giá:");
                                grid.Item(1).AlignRight().Text($"{hoaDon.GiamGia:N0} VND");

                                grid.Item(1).AlignRight().Text("Tổng thanh toán:").SemiBold();
                                grid.Item(1).AlignRight().Text($"{hoaDon.TongThanhToan:N0} VND").SemiBold();

                                grid.Item(1).AlignRight().Text("Phương thức:");
                                grid.Item(1).AlignRight().Text($"{hoaDon.PhuongThucThanhToan}");
                            });

                            col.Item().PaddingVertical(20);
                            col.Item().AlignCenter().Text("Cảm ơn quý khách và hẹn gặp lại!").Italic();
                        });

                        // --- Footer ---
                        page.Footer()
                            .AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Trang ");
                                x.CurrentPageNumber();
                                x.Span(" / ");
                                x.TotalPages();
                            });
                    });
                });

                // --- 4. Lưu file PDF ---
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "PDF files (*.pdf)|*.pdf",
                    FileName = $"HoaDon_{hoaDon.MaHoaDon}_{khachHang.HoTen.Replace(" ", "")}.pdf" // Tên file gợi ý
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    document.GeneratePdf(saveFileDialog.FileName); // Tạo và lưu file
                                                                   // === SỬA LỖI 3 ===
                    MessageBox.Show($"Đã lưu hóa đơn vào:\n{saveFileDialog.FileName}", "Xuất PDF thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Tùy chọn: Mở file PDF vừa tạo
                    try
                    {
                        Process.Start(new ProcessStartInfo(saveFileDialog.FileName) { UseShellExecute = true });
                    }
                    // === SỬA LỖI 4 ===
                    catch (Exception exOpen) { MessageBox.Show("Không thể tự động mở file PDF: " + exOpen.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                }
            }
            catch (Exception ex)
            {
                // === SỬA LỖI 5 & 6 ===
                MessageBox.Show("Đã xảy ra lỗi khi tạo file PDF hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuiXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(emailKhachDatPhong) || tenKhachDatPhongTam == null)
            {
                MessageBox.Show("Không có thông tin email hoặc thông tin đặt phòng để gửi.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Hiện thông báo chờ (nếu muốn)
                this.Cursor = Cursors.WaitCursor;

                // Gọi EmailService để gửi
                bool success = emailService.SendBookingConfirmation(
                    emailKhachDatPhong,
                    tenKhachDatPhongTam,
                    tenPhongDatTam,
                    ngayCheckInTam,
                    soNgayThueTam
                );

                if (success)
                {
                    MessageBox.Show($"Đã gửi email xác nhận đặt phòng tới {emailKhachDatPhong}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Gửi email thất bại. Vui lòng kiểm tra cấu hình email.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi email: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Tắt nút sau khi gửi (hoặc thất bại) và làm mới form
                this.Cursor = Cursors.Default;
                btnGuiXacNhan.Enabled = false;
                LamMoiDatPhongControls(); // Giờ thì làm mới
            }
        }

        private void btnGuiEmailHD_Click(object sender, EventArgs e)
        {
            if (maPhieuThueDangChon == -1 || string.IsNullOrWhiteSpace(emailKhachHoaDon))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn đã thanh toán có email khách hàng để gửi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Lấy lại các thông tin cần thiết
                var hoaDon = hoaDonService.GetHoaDonByPhieuThue(maPhieuThueDangChon);
                var phieuThue = phieuThueService.GetPhieuThueById(maPhieuThueDangChon);
                var chiTietDV = hoaDonService.GetChiTietDichVu(maPhieuThueDangChon);

                if (hoaDon == null || phieuThue == null)
                {
                    MessageBox.Show("Không tìm thấy đủ thông tin hóa đơn để gửi email.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Hiện thông báo chờ
                this.Cursor = Cursors.WaitCursor;

                // Gọi EmailService
                bool success = emailService.SendInvoiceEmail(emailKhachHoaDon, hoaDon, phieuThue, chiTietDV);

                if (success)
                {
                    MessageBox.Show($"Đã gửi email hóa đơn tới {emailKhachHoaDon}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Gửi email thất bại. Vui lòng kiểm tra cấu hình email.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi email hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                // Không cần tắt nút ở đây vì khi chọn dòng khác nó sẽ tự cập nhật
            }
        }
    }
}