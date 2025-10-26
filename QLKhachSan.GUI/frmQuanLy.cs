using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Diagnostics; // Để mở file
using QLKhachSan.BUS;
using QLKhachSan.DAL.Models;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QLKhachSan.GUI
{
    public partial class frmQuanLy : Form
    {

        // Biến lưu trạng thái sắp xếp: true = giảm dần, false = tăng dần
        private bool sapXepGiamDan = true; // Mặc định lần đầu nhấn là giảm dần
        // Khai báo tất cả các Service cần dùng
        PhongService phongService = new PhongService();
        LoaiPhongService loaiPhongService = new LoaiPhongService();
        NhanVienService nhanVienService = new NhanVienService();
        DichVuService dichVuService = new DichVuService();
        ThongKeService thongKeService = new ThongKeService();

        // Biến tạm để lưu trữ danh sách Loại phòng và Chức vụ
        List<Loaiphong> dsLoaiPhong;
        List<Chucvu> dsChucVu;

        public frmQuanLy()
        {
            InitializeComponent();
        }

        private void frmQuanLy_Load(object sender, EventArgs e)
        {
            // Tối ưu: Tải danh sách ComboBox 1 LẦN DUY NHẤT
            dsLoaiPhong = loaiPhongService.GetTatCaLoaiPhong();
            dsChucVu = nhanVienService.GetTatCaChucVu();

            // Set form maximize
            this.WindowState = FormWindowState.Maximized;

            // Tải tab đầu tiên
            LoadTabPhong();
        }

        private void tabControlQuanLy_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Tải dữ liệu cho tab tương ứng khi được chọn
            if (tabControlQuanLy.SelectedTab == tpPhong)
            {
                LoadTabPhong();
            }
            else if (tabControlQuanLy.SelectedTab == tpNhanVien)
            {
                LoadTabNhanVien();
            }
            else if (tabControlQuanLy.SelectedTab == tpDichVu)
            {
                LoadTabDichVu();
            }
            else if (tabControlQuanLy.SelectedTab == tpThongKe)
            {
                LoadTabThongKe();
            }
        }

        #region ================== TAB 1: QUẢN LÝ PHÒNG ==================

        private void LoadTabPhong()
        {
            // 1. Tải ComboBox Loại phòng
            cboLoaiPhong.DataSource = dsLoaiPhong;
            cboLoaiPhong.DisplayMember = "TenLoaiPhong";
            cboLoaiPhong.ValueMember = "MaLoaiPhong";

            // 2. Tải DataGridView
            LoadDgvPhong();

            // 3. Làm mới controls
            LamMoiPhongControls();
        }

        private void LoadDgvPhong()
        {
            // Tải danh sách phòng (đã bao gồm thông tin loại phòng)
            dgvPhong.DataSource = phongService.GetTatCaPhong()
                .Select(p => new
                {
                    p.MaPhong,
                    p.TenPhong,
                    p.MaLoaiPhong, // Giữ lại mã để xử lý ComboBox
                    TenLoaiPhong = p.MaLoaiPhongNavigation.TenLoaiPhong,
                    p.TrangThai,
                    DonGia = p.MaLoaiPhongNavigation.DonGia
                }).ToList();

            // Ẩn cột MaLoaiPhong (chỉ dùng để xử lý logic)
            dgvPhong.Columns["MaLoaiPhong"].Visible = false;
        }

        private void LamMoiPhongControls()
        {
            txtMaPhong.Text = "";
            txtTenPhong.Text = "";
            txtTrangThaiPhong.Text = "Trống";
            txtDonGiaPhong.Text = "";
            cboLoaiPhong.SelectedIndex = -1;
            txtMaPhong.Enabled = true;
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhong.Rows[e.RowIndex];

                // Đổ dữ liệu từ Grid lên các TextBox
                txtMaPhong.Text = row.Cells["MaPhong"].Value.ToString();
                txtTenPhong.Text = row.Cells["TenPhong"].Value.ToString();
                txtTrangThaiPhong.Text = row.Cells["TrangThai"].Value.ToString();
                txtDonGiaPhong.Text = row.Cells["DonGia"].Value.ToString();

                // Set ComboBox
                cboLoaiPhong.SelectedValue = row.Cells["MaLoaiPhong"].Value;

                // Khóa TextBox Mã
                txtMaPhong.Enabled = false;
            }
        }

        private void cboLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Tự động cập nhật Đơn giá khi chọn Loại phòng
            if (cboLoaiPhong.SelectedItem is Loaiphong lp)
            {
                txtDonGiaPhong.Text = lp.DonGia.ToString("N0"); // Format 1,000,000
            }
        }

        private void btnThemPhong_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboLoaiPhong.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn loại phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Phong p = new Phong
                {
                    MaPhong = txtMaPhong.Text,
                    TenPhong = txtTenPhong.Text,
                    TrangThai = txtTrangThaiPhong.Text,
                    MaLoaiPhong = cboLoaiPhong.SelectedValue.ToString()
                };

                phongService.ThemPhong(p);

                MessageBox.Show("Thêm phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDgvPhong();
                LamMoiPhongControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaPhong_Click(object sender, EventArgs e)
        {
            if (txtMaPhong.Enabled || string.IsNullOrEmpty(txtMaPhong.Text))
            {
                MessageBox.Show("Vui lòng chọn một phòng từ danh sách để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Phong p = new Phong
                {
                    MaPhong = txtMaPhong.Text,
                    TenPhong = txtTenPhong.Text,
                    TrangThai = txtTrangThaiPhong.Text,
                    MaLoaiPhong = cboLoaiPhong.SelectedValue.ToString()
                };

                phongService.SuaPhong(p);

                MessageBox.Show("Cập nhật phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDgvPhong();
                LamMoiPhongControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaPhong_Click(object sender, EventArgs e)
        {
            if (txtMaPhong.Enabled || string.IsNullOrEmpty(txtMaPhong.Text))
            {
                MessageBox.Show("Vui lòng chọn một phòng từ danh sách để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa phòng {txtMaPhong.Text}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    phongService.XoaPhong(txtMaPhong.Text);
                    MessageBox.Show("Xóa phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDgvPhong();
                    LamMoiPhongControls();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoiPhong_Click(object sender, EventArgs e)
        {
            LamMoiPhongControls();
        }

        #endregion

        #region ================== TAB 2: QUẢN LÝ NHÂN VIÊN ==================

        private void LoadTabNhanVien()
        {
            // 1. Tải ComboBox Chức vụ
            cboChucVu.DataSource = dsChucVu;
            cboChucVu.DisplayMember = "TenChucVu";
            cboChucVu.ValueMember = "MaChucVu";

            // 2. Tải DataGridView
            LoadDgvNhanVien();

            // 3. Làm mới controls
            LamMoiNhanVienControls();
        }

        private void LoadDgvNhanVien()
        {
            string tuKhoa = txtTimKiemNV.Text.Trim().ToLower();

            var dsNhanVien = nhanVienService.GetTatCaNhanVien()
                .Select(nv => new
                {
                    nv.MaNv,
                    nv.HoTen,
                    nv.MaChucVu, // Giữ lại mã
                    TenChucVu = nv.MaChucVuNavigation.TenChucVu,
                    nv.Cmnd,
                    nv.Sdt,
                    nv.Email,
                    nv.TrangThai
                    // Không hiển thị Mật khẩu
                }).ToList();

            // Lọc nếu có từ khóa
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                dsNhanVien = dsNhanVien.Where(nv =>
                    nv.MaNv.ToLower().Contains(tuKhoa) ||
                    nv.HoTen.ToLower().Contains(tuKhoa) ||
                    nv.Cmnd.Contains(tuKhoa) ||
                    nv.Sdt.Contains(tuKhoa) ||
                    nv.Email.ToLower().Contains(tuKhoa)
                ).ToList();
            }

            dgvNhanVien.DataSource = dsNhanVien;
            dgvNhanVien.Columns["MaChucVu"].Visible = false;
        }

        private void LamMoiNhanVienControls()
        {
            txtMaNV.Text = "";
            txtHoTenNV.Text = "";
            txtTrangThaiNV.Text = "Đang làm việc";
            txtCmndNV.Text = "";
            txtSdtNV.Text = "";
            txtEmailNV.Text = "";
            txtMatKhauNV.Text = "";
            cboChucVu.SelectedIndex = -1;
            txtMaNV.Enabled = true;
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                txtMaNV.Text = row.Cells["MaNv"].Value.ToString();
                txtHoTenNV.Text = row.Cells["HoTen"].Value.ToString();
                txtTrangThaiNV.Text = row.Cells["TrangThai"].Value.ToString();

                // === SỬA Ở ĐÂY ===
                txtCmndNV.Text = row.Cells["Cmnd"].Value?.ToString(); // Thêm .Value
                txtSdtNV.Text = row.Cells["Sdt"].Value?.ToString();   // Thêm .Value
                txtEmailNV.Text = row.Cells["Email"].Value?.ToString(); // Thêm .Value
                                                                        // ==================

                cboChucVu.SelectedValue = row.Cells["MaChucVu"].Value;

                txtMatKhauNV.Text = ""; // Không hiển thị mật khẩu cũ
                txtMaNV.Enabled = false;
            }
        }

        private void btnThemNV_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboChucVu.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn chức vụ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtMatKhauNV.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu cho tài khoản mới.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Nhanvien nv = new Nhanvien
                {
                    MaNv = txtMaNV.Text,
                    HoTen = txtHoTenNV.Text,
                    MaChucVu = cboChucVu.SelectedValue.ToString(),
                    TrangThai = txtTrangThaiNV.Text,
                    Cmnd = txtCmndNV.Text,
                    Sdt = txtSdtNV.Text,
                    Email = txtEmailNV.Text,
                    MatKhau = txtMatKhauNV.Text // LƯU Ý: Cần mã hóa ở dự án thật
                };

                nhanVienService.ThemNhanVien(nv);

                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDgvNhanVien();
                LamMoiNhanVienControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaNV_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Enabled || string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn một nhân viên từ danh sách để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Phải lấy nhân viên cũ từ CSDL để giữ mật khẩu (nếu không đổi)
                var nv = nhanVienService.GetNhanVien(txtMaNV.Text);
                if (nv == null)
                {
                    MessageBox.Show("Không tìm thấy nhân viên này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cập nhật thông tin
                nv.HoTen = txtHoTenNV.Text;
                nv.MaChucVu = cboChucVu.SelectedValue.ToString();
                nv.TrangThai = txtTrangThaiNV.Text;
                nv.Cmnd = txtCmndNV.Text;
                nv.Sdt = txtSdtNV.Text;
                nv.Email = txtEmailNV.Text;

                // Chỉ cập nhật mật khẩu nếu người dùng nhập mật khẩu mới
                if (!string.IsNullOrWhiteSpace(txtMatKhauNV.Text))
                {
                    nv.MatKhau = txtMatKhauNV.Text; // Cần mã hóa
                }

                nhanVienService.SuaNhanVien(nv);

                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDgvNhanVien();
                LamMoiNhanVienControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaNV_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Enabled || string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn một nhân viên từ danh sách để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa nhân viên {txtHoTenNV.Text}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    nhanVienService.XoaNhanVien(txtMaNV.Text);
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDgvNhanVien();
                    LamMoiNhanVienControls();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoiNV_Click(object sender, EventArgs e)
        {
            LamMoiNhanVienControls();
        }

        private void txtTimKiemNV_TextChanged(object sender, EventArgs e)
        {
            LoadDgvNhanVien();
        }

        #endregion

        #region ================== TAB 3: QUẢN LÝ DỊCH VỤ ==================

        private void LoadTabDichVu()
        {
            LoadDgvDichVu();
            LamMoiDichVuControls();
        }

        private void LoadDgvDichVu()
        {
            dgvDichVu.DataSource = dichVuService.GetTatCaDichVu();
        }

        private void LamMoiDichVuControls()
        {
            txtMaDV.Text = "";
            txtTenDV.Text = "";
            txtDonViThucHien.Text = "";
            txtDonGiaDV.Text = "";
            txtDonViTinh.Text = "";
            txtMaDV.Enabled = true;
        }

        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDichVu.Rows[e.RowIndex];

                txtMaDV.Text = row.Cells["MaDv"].Value.ToString();
                txtTenDV.Text = row.Cells["TenDv"].Value.ToString();

                // === FIX HERE ===
                txtDonViThucHien.Text = row.Cells["DonViThucHien"].Value?.ToString(); // Add .Value
                                                                                      // =================

                txtDonGiaDV.Text = row.Cells["DonGia"].Value.ToString();

                // === FIX HERE ===
                txtDonViTinh.Text = row.Cells["DonViTinh"].Value?.ToString(); // Add .Value
                                                                              // =================

                txtMaDV.Enabled = false;
            }
        }

        private void btnThemDV_Click(object sender, EventArgs e)
        {
            try
            {
                Dichvu dv = new Dichvu
                {
                    MaDv = txtMaDV.Text,
                    TenDv = txtTenDV.Text,
                    DonViThucHien = txtDonViThucHien.Text,
                    DonGia = decimal.Parse(txtDonGiaDV.Text),
                    DonViTinh = txtDonViTinh.Text
                };

                dichVuService.ThemDichVu(dv);
                MessageBox.Show("Thêm dịch vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDgvDichVu();
                LamMoiDichVuControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaDV_Click(object sender, EventArgs e)
        {
            if (txtMaDV.Enabled || string.IsNullOrEmpty(txtMaDV.Text))
            {
                MessageBox.Show("Vui lòng chọn một dịch vụ từ danh sách để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Dichvu dv = new Dichvu
                {
                    MaDv = txtMaDV.Text,
                    TenDv = txtTenDV.Text,
                    DonViThucHien = txtDonViThucHien.Text,
                    DonGia = decimal.Parse(txtDonGiaDV.Text),
                    DonViTinh = txtDonViTinh.Text
                };

                dichVuService.SuaDichVu(dv);
                MessageBox.Show("Cập nhật dịch vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDgvDichVu();
                LamMoiDichVuControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaDV_Click(object sender, EventArgs e)
        {
            if (txtMaDV.Enabled || string.IsNullOrEmpty(txtMaDV.Text))
            {
                MessageBox.Show("Vui lòng chọn một dịch vụ từ danh sách để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa dịch vụ {txtTenDV.Text}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    dichVuService.XoaDichVu(txtMaDV.Text);
                    MessageBox.Show("Xóa dịch vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDgvDichVu();
                    LamMoiDichVuControls();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoiDV_Click(object sender, EventArgs e)
        {
            LamMoiDichVuControls();
        }


        #endregion

        #region ================== TAB 4: THỐNG KÊ ==================

        private void LoadTabThongKe()
        {
            LamMoiThongKeControls();
        }

        private void LamMoiThongKeControls()
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            txtTongDoanhThu.Text = "0";
            dgvThongKe.DataSource = null;

            // === TẮT CÁC NÚT KHI LÀM MỚI ===
            btnInThongKe.Enabled = false;
            btnSapXepTK.Enabled = false;
            // =================================
            // === RESET TRẠNG THÁI SẮP XẾP ===
            sapXepGiamDan = true; // Reset về mặc định (giảm dần)
            btnSapXepTK.Text = "Sắp xếp"; // Reset chữ trên nút
            // =================================
        }

        private void btnInThongKe_Click(object sender, EventArgs e)
        {
            // Lấy DataSource dưới dạng IEnumerable (kiểu chung)
            var dataSourceObject = dgvThongKe.DataSource;

            // Kiểm tra xem DataSource có phải là một danh sách không và có dữ liệu không
            if (dataSourceObject == null || !(dataSourceObject is System.Collections.IEnumerable enumerableDataSource) || !enumerableDataSource.Cast<object>().Any())
            {
                MessageBox.Show("Không có dữ liệu thống kê để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime tuNgay = dtpTuNgay.Value;
            DateTime denNgay = dtpDenNgay.Value;
            string tongDoanhThuStr = txtTongDoanhThu.Text; // Lấy tổng đã tính từ TextBox

            try
            {
                QuestPDF.Settings.License = LicenseType.Community;

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(40);
                        page.DefaultTextStyle(ts => ts.FontSize(9).FontFamily(Fonts.Calibri));

                        // Header
                        page.Header()
                            .Column(col =>
                            {
                                col.Item().AlignCenter().Text("BÁO CÁO DOANH THU").Bold().FontSize(16);
                                col.Item().AlignCenter().Text($"Từ ngày: {tuNgay:dd/MM/yyyy} - Đến ngày: {denNgay:dd/MM/yyyy}").FontSize(10);
                                col.Item().PaddingBottom(10).BorderBottom(1).BorderColor(Colors.Grey.Lighten1);
                            });

                        // Content (Bảng thống kê)
                        page.Content()
                            .PaddingVertical(10)
                            .Table(table =>
                            {
                                // Định nghĩa các cột
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(50); // Mã HĐ
                                    columns.ConstantColumn(60); // Mã PT
                                    columns.ConstantColumn(100); // Ngày Lập
                                    columns.RelativeColumn();   // Tiền phòng
                                    columns.RelativeColumn();   // Tiền DV
                                    columns.RelativeColumn();   // Tổng TT
                                    columns.RelativeColumn();   // PTTT
                                    columns.ConstantColumn(50); // Mã NV
                                });

                                // Header của bảng
                                table.Header(header =>
                                {
                                    header.Cell().Text("Mã HĐ").SemiBold();
                                    header.Cell().Text("Mã PT").SemiBold();
                                    header.Cell().Text("Ngày Lập").SemiBold();
                                    header.Cell().AlignRight().Text("Tiền Phòng").SemiBold();
                                    header.Cell().AlignRight().Text("Tiền DV").SemiBold();
                                    header.Cell().AlignRight().Text("Tổng TT").SemiBold();
                                    header.Cell().Text("PTTT").SemiBold();
                                    header.Cell().Text("Mã NV").SemiBold();
                                });

                                // Dữ liệu từng dòng (Sử dụng Reflection)
                                foreach (var item in enumerableDataSource)
                                {
                                    try
                                    {
                                        // Lấy các thuộc tính bằng Reflection
                                        var maHoaDonProp = item.GetType().GetProperty("MaHoaDon");
                                        var maPhieuThueProp = item.GetType().GetProperty("MaPhieuThue");
                                        var ngayLapHdProp = item.GetType().GetProperty("NgayLapHd");
                                        var tongTienPhongProp = item.GetType().GetProperty("TongTienPhong");
                                        var tongTienDichVuProp = item.GetType().GetProperty("TongTienDichVu");
                                        var tongThanhToanProp = item.GetType().GetProperty("TongThanhToan");
                                        var phuongThucThanhToanProp = item.GetType().GetProperty("PhuongThucThanhToan");
                                        var maNvProp = item.GetType().GetProperty("MaNV"); // Dùng MaNV

                                        // Lấy giá trị (có kiểm tra null)
                                        string maHoaDon = maHoaDonProp?.GetValue(item)?.ToString() ?? string.Empty;
                                        string maPhieuThue = maPhieuThueProp?.GetValue(item)?.ToString() ?? string.Empty;
                                        DateTime ngayLapHd = (DateTime)(ngayLapHdProp?.GetValue(item) ?? DateTime.MinValue);
                                        decimal tongTienPhong = (decimal)(tongTienPhongProp?.GetValue(item) ?? 0m);
                                        decimal tongTienDichVu = (decimal)(tongTienDichVuProp?.GetValue(item) ?? 0m);
                                        decimal tongThanhToan = (decimal)(tongThanhToanProp?.GetValue(item) ?? 0m);
                                        string phuongThucThanhToan = phuongThucThanhToanProp?.GetValue(item)?.ToString() ?? string.Empty;
                                        string maNV = maNvProp?.GetValue(item)?.ToString() ?? string.Empty;

                                        // Điền vào bảng PDF
                                        table.Cell().Text(maHoaDon);
                                        table.Cell().Text(maPhieuThue);
                                        table.Cell().Text($"{ngayLapHd:dd/MM/yyyy HH:mm}");
                                        table.Cell().AlignRight().Text($"{tongTienPhong:N0}");
                                        table.Cell().AlignRight().Text($"{tongTienDichVu:N0}");
                                        table.Cell().AlignRight().Text($"{tongThanhToan:N0}");
                                        table.Cell().Text(phuongThucThanhToan);
                                        table.Cell().Text(maNV);
                                    }
                                    catch (Exception exReflect)
                                    {
                                        // Ghi lỗi vào ô đầu tiên nếu không đọc được thuộc tính
                                        table.Cell().ColumnSpan(8).Text($"Lỗi đọc dữ liệu dòng: {exReflect.Message}").FontColor(Colors.Red.Medium);
                                        Debug.WriteLine($"Reflection error in PDF generation: {exReflect}");
                                    }
                                }

                                // Dòng tổng cộng
                                table.Cell().ColumnSpan(5).AlignRight().Text("TỔNG CỘNG DOANH THU:").Bold();
                                table.Cell().AlignRight().Text(tongDoanhThuStr).Bold(); // Lấy từ TextBox cho đơn giản
                                table.Cell().ColumnSpan(2); // Bỏ trống 2 ô cuối
                            });

                        // Footer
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

                // Lưu file PDF
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "PDF files (*.pdf)|*.pdf",
                    FileName = $"BaoCaoDoanhThu_{tuNgay:yyyyMMdd}_{denNgay:yyyyMMdd}.pdf"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    document.GeneratePdf(saveFileDialog.FileName);
                    MessageBox.Show($"Đã lưu báo cáo vào:\n{saveFileDialog.FileName}", "Xuất PDF thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở file
                    try { Process.Start(new ProcessStartInfo(saveFileDialog.FileName) { UseShellExecute = true }); }
                    catch (Exception exOpen) { MessageBox.Show("Không thể tự động mở file PDF: " + exOpen.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi tạo file PDF báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoiTK_Click(object sender, EventArgs e)
        {
            LamMoiThongKeControls();
        }

        #endregion

        private void btnSapXepTK_Click(object sender, EventArgs e)
        {
            // Lấy DataSource dưới dạng IEnumerable
            var dataSourceObject = dgvThongKe.DataSource;

            // Kiểm tra xem có phải là danh sách và có dữ liệu không
            if (dataSourceObject == null || !(dataSourceObject is System.Collections.IEnumerable enumerableDataSource) || !enumerableDataSource.Cast<object>().Any())
            {
                MessageBox.Show("Không có dữ liệu để sắp xếp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Chuyển IEnumerable sang List<dynamic> để dễ sắp xếp
                // Lưu ý: Cần đảm bảo các thuộc tính được truy cập đúng tên
                var dataList = enumerableDataSource.Cast<dynamic>().ToList();

                // Thực hiện sắp xếp
                if (sapXepGiamDan)
                {
                    // Sắp xếp giảm dần theo Tổng thanh toán
                    dataList = dataList.OrderByDescending(item => (decimal)item.TongThanhToan).ToList();
                    sapXepGiamDan = false; // Lần nhấn tiếp theo sẽ là tăng dần
                    btnSapXepTK.Text = "Sắp xếp (Tăng)";
                }
                else
                {
                    // Sắp xếp tăng dần theo Tổng thanh toán
                    dataList = dataList.OrderBy(item => (decimal)item.TongThanhToan).ToList();
                    sapXepGiamDan = true; // Lần nhấn tiếp theo sẽ là giảm dần
                    btnSapXepTK.Text = "Sắp xếp (Giảm)";
                }

                // Cập nhật lại DataSource cho DataGridView
                dgvThongKe.DataSource = null; // Xóa nguồn cũ
                dgvThongKe.DataSource = dataList; // Gán nguồn đã sắp xếp
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sắp xếp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date; // Lấy ngày, bỏ qua giờ
                DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1); // Lấy đến 23:59:59 của ngày

                var dsHoaDon = thongKeService.ThongKeDoanhThu(tuNgay, denNgay);

                // Tạo danh sách kết quả với kiểu dữ liệu cụ thể (quan trọng)
                var ketQuaThongKe = dsHoaDon.Select(hd => new {
                    hd.MaHoaDon,
                    hd.MaPhieuThue,
                    hd.NgayLapHd,
                    hd.TongTienPhong,
                    hd.TongTienDichVu,
                    hd.TongThanhToan,
                    hd.PhuongThucThanhToan,
                    MaNV = hd.MaNvlapHd // Đổi tên thuộc tính để khớp với code PDF
                }).ToList(); // Chuyển thành List

                // Gán DataSource
                dgvThongKe.DataSource = ketQuaThongKe;

                // Tính tổng doanh thu
                decimal tongDoanhThu = ketQuaThongKe.Sum(hd => hd.TongThanhToan); // Tính tổng từ kết quả
                txtTongDoanhThu.Text = tongDoanhThu.ToString("N0") + " VND";

                // Kích hoạt nút sau khi có dữ liệu
                bool coDuLieu = ketQuaThongKe.Any();
                btnInThongKe.Enabled = coDuLieu;
                btnSapXepTK.Enabled = coDuLieu;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Tắt nút nếu có lỗi
                dgvThongKe.DataSource = null; // Xóa dữ liệu cũ nếu lỗi
                txtTongDoanhThu.Text = "0 VND";
                btnInThongKe.Enabled = false;
                btnSapXepTK.Enabled = false;
            }
        }
    }
}