namespace QLKhachSan.GUI
{
    partial class frmQuanLy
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
            tabControlQuanLy = new TabControl();
            tpPhong = new TabPage();
            groupBox2 = new GroupBox();
            dgvPhong = new DataGridView();
            groupBox1 = new GroupBox();
            btnLamMoiPhong = new Button();
            btnXoaPhong = new Button();
            btnSuaPhong = new Button();
            btnThemPhong = new Button();
            cboLoaiPhong = new ComboBox();
            txtDonGiaPhong = new TextBox();
            label5 = new Label();
            txtTrangThaiPhong = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txtTenPhong = new TextBox();
            label2 = new Label();
            txtMaPhong = new TextBox();
            label1 = new Label();
            tpNhanVien = new TabPage();
            groupBox3 = new GroupBox();
            dgvNhanVien = new DataGridView();
            txtTimKiemNV = new TextBox();
            label15 = new Label();
            groupBox4 = new GroupBox();
            txtMatKhauNV = new TextBox();
            label14 = new Label();
            txtEmailNV = new TextBox();
            label13 = new Label();
            txtSdtNV = new TextBox();
            label12 = new Label();
            txtCmndNV = new TextBox();
            label11 = new Label();
            btnLamMoiNV = new Button();
            btnXoaNV = new Button();
            btnSuaNV = new Button();
            btnThemNV = new Button();
            cboChucVu = new ComboBox();
            txtTrangThaiNV = new TextBox();
            label6 = new Label();
            label7 = new Label();
            txtHoTenNV = new TextBox();
            label9 = new Label();
            txtMaNV = new TextBox();
            label10 = new Label();
            tpDichVu = new TabPage();
            groupBox5 = new GroupBox();
            dgvDichVu = new DataGridView();
            groupBox6 = new GroupBox();
            txtDonViTinh = new TextBox();
            label19 = new Label();
            txtDonViThucHien = new TextBox();
            label8 = new Label();
            btnLamMoiDV = new Button();
            btnXoaDV = new Button();
            btnSuaDV = new Button();
            btnThemDV = new Button();
            txtDonGiaDV = new TextBox();
            label16 = new Label();
            txtTenDV = new TextBox();
            label17 = new Label();
            txtMaDV = new TextBox();
            label18 = new Label();
            tpThongKe = new TabPage();
            groupBox8 = new GroupBox();
            dgvThongKe = new DataGridView();
            groupBox7 = new GroupBox();
            btnLamMoiTK = new Button();
            btnSapXepTK = new Button();
            btnInThongKe = new Button();
            btnThongKe = new Button();
            txtTongDoanhThu = new TextBox();
            label23 = new Label();
            dtpDenNgay = new DateTimePicker();
            label22 = new Label();
            dtpTuNgay = new DateTimePicker();
            label21 = new Label();
            label20 = new Label();
            tabControlQuanLy.SuspendLayout();
            tpPhong.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).BeginInit();
            groupBox1.SuspendLayout();
            tpNhanVien.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            groupBox4.SuspendLayout();
            tpDichVu.SuspendLayout();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            groupBox6.SuspendLayout();
            tpThongKe.SuspendLayout();
            groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).BeginInit();
            groupBox7.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlQuanLy
            // 
            tabControlQuanLy.Controls.Add(tpPhong);
            tabControlQuanLy.Controls.Add(tpNhanVien);
            tabControlQuanLy.Controls.Add(tpDichVu);
            tabControlQuanLy.Controls.Add(tpThongKe);
            tabControlQuanLy.Dock = DockStyle.Fill;
            tabControlQuanLy.Font = new Font("Segoe UI", 9.75F);
            tabControlQuanLy.Location = new Point(0, 0);
            tabControlQuanLy.Margin = new Padding(3, 4, 3, 4);
            tabControlQuanLy.Name = "tabControlQuanLy";
            tabControlQuanLy.SelectedIndex = 0;
            tabControlQuanLy.Size = new Size(1079, 775);
            tabControlQuanLy.TabIndex = 0;
            tabControlQuanLy.SelectedIndexChanged += tabControlQuanLy_SelectedIndexChanged;
            // 
            // tpPhong
            // 
            tpPhong.Controls.Add(groupBox2);
            tpPhong.Controls.Add(groupBox1);
            tpPhong.Location = new Point(4, 30);
            tpPhong.Margin = new Padding(3, 4, 3, 4);
            tpPhong.Name = "tpPhong";
            tpPhong.Padding = new Padding(3, 4, 3, 4);
            tpPhong.Size = new Size(1071, 741);
            tpPhong.TabIndex = 0;
            tpPhong.Text = "Phòng";
            tpPhong.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(dgvPhong);
            groupBox2.Location = new Point(9, 233);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(1051, 491);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách các phòng";
            // 
            // dgvPhong
            // 
            dgvPhong.AllowUserToAddRows = false;
            dgvPhong.AllowUserToDeleteRows = false;
            dgvPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhong.Dock = DockStyle.Fill;
            dgvPhong.Location = new Point(3, 26);
            dgvPhong.Margin = new Padding(3, 4, 3, 4);
            dgvPhong.MultiSelect = false;
            dgvPhong.Name = "dgvPhong";
            dgvPhong.ReadOnly = true;
            dgvPhong.RowHeadersWidth = 51;
            dgvPhong.RowTemplate.Height = 25;
            dgvPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhong.Size = new Size(1045, 461);
            dgvPhong.TabIndex = 0;
            dgvPhong.CellClick += dgvPhong_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(btnLamMoiPhong);
            groupBox1.Controls.Add(btnXoaPhong);
            groupBox1.Controls.Add(btnSuaPhong);
            groupBox1.Controls.Add(btnThemPhong);
            groupBox1.Controls.Add(cboLoaiPhong);
            groupBox1.Controls.Add(txtDonGiaPhong);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtTrangThaiPhong);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTenPhong);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtMaPhong);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(9, 8);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(1051, 217);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin phòng";
            // 
            // btnLamMoiPhong
            // 
            btnLamMoiPhong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoiPhong.Location = new Point(922, 163);
            btnLamMoiPhong.Margin = new Padding(3, 4, 3, 4);
            btnLamMoiPhong.Name = "btnLamMoiPhong";
            btnLamMoiPhong.Size = new Size(109, 47);
            btnLamMoiPhong.TabIndex = 13;
            btnLamMoiPhong.Text = "Làm mới";
            btnLamMoiPhong.UseVisualStyleBackColor = true;
            btnLamMoiPhong.Click += btnLamMoiPhong_Click;
            // 
            // btnXoaPhong
            // 
            btnXoaPhong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoaPhong.Location = new Point(922, 113);
            btnXoaPhong.Margin = new Padding(3, 4, 3, 4);
            btnXoaPhong.Name = "btnXoaPhong";
            btnXoaPhong.Size = new Size(109, 47);
            btnXoaPhong.TabIndex = 12;
            btnXoaPhong.Text = "Xóa";
            btnXoaPhong.UseVisualStyleBackColor = true;
            btnXoaPhong.Click += btnXoaPhong_Click;
            // 
            // btnSuaPhong
            // 
            btnSuaPhong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSuaPhong.Location = new Point(922, 64);
            btnSuaPhong.Margin = new Padding(3, 4, 3, 4);
            btnSuaPhong.Name = "btnSuaPhong";
            btnSuaPhong.Size = new Size(109, 47);
            btnSuaPhong.TabIndex = 11;
            btnSuaPhong.Text = "Sửa";
            btnSuaPhong.UseVisualStyleBackColor = true;
            btnSuaPhong.Click += btnSuaPhong_Click;
            // 
            // btnThemPhong
            // 
            btnThemPhong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThemPhong.Location = new Point(922, 15);
            btnThemPhong.Margin = new Padding(3, 4, 3, 4);
            btnThemPhong.Name = "btnThemPhong";
            btnThemPhong.Size = new Size(109, 47);
            btnThemPhong.TabIndex = 10;
            btnThemPhong.Text = "Thêm";
            btnThemPhong.UseVisualStyleBackColor = true;
            btnThemPhong.Click += btnThemPhong_Click;
            // 
            // cboLoaiPhong
            // 
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.FormattingEnabled = true;
            cboLoaiPhong.Location = new Point(130, 157);
            cboLoaiPhong.Margin = new Padding(3, 4, 3, 4);
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Size = new Size(297, 29);
            cboLoaiPhong.TabIndex = 9;
            cboLoaiPhong.SelectedIndexChanged += cboLoaiPhong_SelectedIndexChanged;
            // 
            // txtDonGiaPhong
            // 
            txtDonGiaPhong.Location = new Point(554, 104);
            txtDonGiaPhong.Margin = new Padding(3, 4, 3, 4);
            txtDonGiaPhong.Name = "txtDonGiaPhong";
            txtDonGiaPhong.ReadOnly = true;
            txtDonGiaPhong.Size = new Size(297, 29);
            txtDonGiaPhong.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(450, 108);
            label5.Name = "label5";
            label5.Size = new Size(70, 23);
            label5.TabIndex = 7;
            label5.Text = "Đơn giá";
            // 
            // txtTrangThaiPhong
            // 
            txtTrangThaiPhong.Location = new Point(554, 50);
            txtTrangThaiPhong.Margin = new Padding(3, 4, 3, 4);
            txtTrangThaiPhong.Name = "txtTrangThaiPhong";
            txtTrangThaiPhong.Size = new Size(297, 29);
            txtTrangThaiPhong.TabIndex = 6;
            txtTrangThaiPhong.Text = "Trống";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(450, 54);
            label4.Name = "label4";
            label4.Size = new Size(87, 23);
            label4.TabIndex = 5;
            label4.Text = "Trạng thái";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 160);
            label3.Name = "label3";
            label3.Size = new Size(96, 23);
            label3.TabIndex = 4;
            label3.Text = "Loại phòng";
            // 
            // txtTenPhong
            // 
            txtTenPhong.Location = new Point(130, 104);
            txtTenPhong.Margin = new Padding(3, 4, 3, 4);
            txtTenPhong.Name = "txtTenPhong";
            txtTenPhong.Size = new Size(297, 29);
            txtTenPhong.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 107);
            label2.Name = "label2";
            label2.Size = new Size(91, 23);
            label2.TabIndex = 2;
            label2.Text = "Tên phòng";
            // 
            // txtMaPhong
            // 
            txtMaPhong.Location = new Point(130, 50);
            txtMaPhong.Margin = new Padding(3, 4, 3, 4);
            txtMaPhong.Name = "txtMaPhong";
            txtMaPhong.Size = new Size(297, 29);
            txtMaPhong.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 53);
            label1.Name = "label1";
            label1.Size = new Size(89, 23);
            label1.TabIndex = 0;
            label1.Text = "Mã phòng";
            // 
            // tpNhanVien
            // 
            tpNhanVien.Controls.Add(groupBox3);
            tpNhanVien.Controls.Add(groupBox4);
            tpNhanVien.Location = new Point(4, 30);
            tpNhanVien.Margin = new Padding(3, 4, 3, 4);
            tpNhanVien.Name = "tpNhanVien";
            tpNhanVien.Padding = new Padding(3, 4, 3, 4);
            tpNhanVien.Size = new Size(1071, 741);
            tpNhanVien.TabIndex = 1;
            tpNhanVien.Text = "Nhân viên";
            tpNhanVien.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox3.Controls.Add(dgvNhanVien);
            groupBox3.Controls.Add(txtTimKiemNV);
            groupBox3.Controls.Add(label15);
            groupBox3.Location = new Point(9, 283);
            groupBox3.Margin = new Padding(3, 4, 3, 4);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 4, 3, 4);
            groupBox3.Size = new Size(1051, 441);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Danh sách nhân viên";
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AllowUserToDeleteRows = false;
            dgvNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Location = new Point(7, 57);
            dgvNhanVien.Margin = new Padding(3, 4, 3, 4);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.RowTemplate.Height = 25;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(1038, 376);
            dgvNhanVien.TabIndex = 2;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
            // 
            // txtTimKiemNV
            // 
            txtTimKiemNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiemNV.Location = new Point(819, 20);
            txtTimKiemNV.Margin = new Padding(3, 4, 3, 4);
            txtTimKiemNV.Name = "txtTimKiemNV";
            txtTimKiemNV.Size = new Size(226, 29);
            txtTimKiemNV.TabIndex = 1;
            txtTimKiemNV.TextChanged += txtTimKiemNV_TextChanged;
            // 
            // label15
            // 
            label15.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label15.AutoSize = true;
            label15.Location = new Point(745, 24);
            label15.Name = "label15";
            label15.Size = new Size(79, 23);
            label15.TabIndex = 0;
            label15.Text = "Tìm kiếm";
            // 
            // groupBox4
            // 
            groupBox4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox4.Controls.Add(txtMatKhauNV);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(txtEmailNV);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(txtSdtNV);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(txtCmndNV);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(btnLamMoiNV);
            groupBox4.Controls.Add(btnXoaNV);
            groupBox4.Controls.Add(btnSuaNV);
            groupBox4.Controls.Add(btnThemNV);
            groupBox4.Controls.Add(cboChucVu);
            groupBox4.Controls.Add(txtTrangThaiNV);
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(txtHoTenNV);
            groupBox4.Controls.Add(label9);
            groupBox4.Controls.Add(txtMaNV);
            groupBox4.Controls.Add(label10);
            groupBox4.Location = new Point(9, 8);
            groupBox4.Margin = new Padding(3, 4, 3, 4);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 4, 3, 4);
            groupBox4.Size = new Size(1051, 267);
            groupBox4.TabIndex = 2;
            groupBox4.TabStop = false;
            groupBox4.Text = "Thông tin nhân viên";
            // 
            // txtMatKhauNV
            // 
            txtMatKhauNV.Location = new Point(551, 210);
            txtMatKhauNV.Margin = new Padding(3, 4, 3, 4);
            txtMatKhauNV.Name = "txtMatKhauNV";
            txtMatKhauNV.PasswordChar = '*';
            txtMatKhauNV.Size = new Size(297, 29);
            txtMatKhauNV.TabIndex = 21;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(456, 214);
            label14.Name = "label14";
            label14.Size = new Size(82, 23);
            label14.TabIndex = 20;
            label14.Text = "Mật khẩu";
            // 
            // txtEmailNV
            // 
            txtEmailNV.Location = new Point(551, 157);
            txtEmailNV.Margin = new Padding(3, 4, 3, 4);
            txtEmailNV.Name = "txtEmailNV";
            txtEmailNV.Size = new Size(297, 29);
            txtEmailNV.TabIndex = 19;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(456, 161);
            label13.Name = "label13";
            label13.Size = new Size(51, 23);
            label13.TabIndex = 18;
            label13.Text = "Email";
            // 
            // txtSdtNV
            // 
            txtSdtNV.Location = new Point(551, 104);
            txtSdtNV.Margin = new Padding(3, 4, 3, 4);
            txtSdtNV.Name = "txtSdtNV";
            txtSdtNV.Size = new Size(297, 29);
            txtSdtNV.TabIndex = 17;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(456, 108);
            label12.Name = "label12";
            label12.Size = new Size(40, 23);
            label12.TabIndex = 16;
            label12.Text = "SĐT";
            // 
            // txtCmndNV
            // 
            txtCmndNV.Location = new Point(551, 50);
            txtCmndNV.Margin = new Padding(3, 4, 3, 4);
            txtCmndNV.Name = "txtCmndNV";
            txtCmndNV.Size = new Size(297, 29);
            txtCmndNV.TabIndex = 15;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(456, 54);
            label11.Name = "label11";
            label11.Size = new Size(61, 23);
            label11.TabIndex = 14;
            label11.Text = "CMND";
            // 
            // btnLamMoiNV
            // 
            btnLamMoiNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoiNV.Location = new Point(923, 205);
            btnLamMoiNV.Margin = new Padding(3, 4, 3, 4);
            btnLamMoiNV.Name = "btnLamMoiNV";
            btnLamMoiNV.Size = new Size(109, 47);
            btnLamMoiNV.TabIndex = 13;
            btnLamMoiNV.Text = "Làm mới";
            btnLamMoiNV.UseVisualStyleBackColor = true;
            btnLamMoiNV.Click += btnLamMoiNV_Click;
            // 
            // btnXoaNV
            // 
            btnXoaNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoaNV.Location = new Point(923, 147);
            btnXoaNV.Margin = new Padding(3, 4, 3, 4);
            btnXoaNV.Name = "btnXoaNV";
            btnXoaNV.Size = new Size(109, 47);
            btnXoaNV.TabIndex = 12;
            btnXoaNV.Text = "Xóa";
            btnXoaNV.UseVisualStyleBackColor = true;
            btnXoaNV.Click += btnXoaNV_Click;
            // 
            // btnSuaNV
            // 
            btnSuaNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSuaNV.Location = new Point(923, 88);
            btnSuaNV.Margin = new Padding(3, 4, 3, 4);
            btnSuaNV.Name = "btnSuaNV";
            btnSuaNV.Size = new Size(109, 47);
            btnSuaNV.TabIndex = 11;
            btnSuaNV.Text = "Sửa";
            btnSuaNV.UseVisualStyleBackColor = true;
            btnSuaNV.Click += btnSuaNV_Click;
            // 
            // btnThemNV
            // 
            btnThemNV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThemNV.Location = new Point(923, 29);
            btnThemNV.Margin = new Padding(3, 4, 3, 4);
            btnThemNV.Name = "btnThemNV";
            btnThemNV.Size = new Size(109, 47);
            btnThemNV.TabIndex = 10;
            btnThemNV.Text = "Thêm";
            btnThemNV.UseVisualStyleBackColor = true;
            btnThemNV.Click += btnThemNV_Click;
            // 
            // cboChucVu
            // 
            cboChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChucVu.FormattingEnabled = true;
            cboChucVu.Location = new Point(130, 157);
            cboChucVu.Margin = new Padding(3, 4, 3, 4);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(297, 29);
            cboChucVu.TabIndex = 9;
            // 
            // txtTrangThaiNV
            // 
            txtTrangThaiNV.Location = new Point(130, 210);
            txtTrangThaiNV.Margin = new Padding(3, 4, 3, 4);
            txtTrangThaiNV.Name = "txtTrangThaiNV";
            txtTrangThaiNV.Size = new Size(297, 29);
            txtTrangThaiNV.TabIndex = 8;
            txtTrangThaiNV.Text = "Đang làm việc";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 213);
            label6.Name = "label6";
            label6.Size = new Size(87, 23);
            label6.TabIndex = 7;
            label6.Text = "Trạng thái";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(17, 160);
            label7.Name = "label7";
            label7.Size = new Size(72, 23);
            label7.TabIndex = 4;
            label7.Text = "Chức vụ";
            // 
            // txtHoTenNV
            // 
            txtHoTenNV.Location = new Point(130, 104);
            txtHoTenNV.Margin = new Padding(3, 4, 3, 4);
            txtHoTenNV.Name = "txtHoTenNV";
            txtHoTenNV.Size = new Size(297, 29);
            txtHoTenNV.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(17, 107);
            label9.Name = "label9";
            label9.Size = new Size(85, 23);
            label9.TabIndex = 2;
            label9.Text = "Họ và Tên";
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(130, 50);
            txtMaNV.Margin = new Padding(3, 4, 3, 4);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(297, 29);
            txtMaNV.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(17, 53);
            label10.Name = "label10";
            label10.Size = new Size(63, 23);
            label10.TabIndex = 0;
            label10.Text = "Mã NV";
            // 
            // tpDichVu
            // 
            tpDichVu.Controls.Add(groupBox5);
            tpDichVu.Controls.Add(groupBox6);
            tpDichVu.Location = new Point(4, 30);
            tpDichVu.Margin = new Padding(3, 4, 3, 4);
            tpDichVu.Name = "tpDichVu";
            tpDichVu.Size = new Size(1071, 741);
            tpDichVu.TabIndex = 2;
            tpDichVu.Text = "Dịch vụ";
            tpDichVu.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            groupBox5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox5.Controls.Add(dgvDichVu);
            groupBox5.Location = new Point(9, 233);
            groupBox5.Margin = new Padding(3, 4, 3, 4);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new Padding(3, 4, 3, 4);
            groupBox5.Size = new Size(1051, 491);
            groupBox5.TabIndex = 3;
            groupBox5.TabStop = false;
            groupBox5.Text = "Danh sách dịch vụ";
            // 
            // dgvDichVu
            // 
            dgvDichVu.AllowUserToAddRows = false;
            dgvDichVu.AllowUserToDeleteRows = false;
            dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDichVu.Dock = DockStyle.Fill;
            dgvDichVu.Location = new Point(3, 26);
            dgvDichVu.Margin = new Padding(3, 4, 3, 4);
            dgvDichVu.MultiSelect = false;
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.ReadOnly = true;
            dgvDichVu.RowHeadersWidth = 51;
            dgvDichVu.RowTemplate.Height = 25;
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.Size = new Size(1045, 461);
            dgvDichVu.TabIndex = 0;
            dgvDichVu.CellClick += dgvDichVu_CellClick;
            // 
            // groupBox6
            // 
            groupBox6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox6.Controls.Add(txtDonViTinh);
            groupBox6.Controls.Add(label19);
            groupBox6.Controls.Add(txtDonViThucHien);
            groupBox6.Controls.Add(label8);
            groupBox6.Controls.Add(btnLamMoiDV);
            groupBox6.Controls.Add(btnXoaDV);
            groupBox6.Controls.Add(btnSuaDV);
            groupBox6.Controls.Add(btnThemDV);
            groupBox6.Controls.Add(txtDonGiaDV);
            groupBox6.Controls.Add(label16);
            groupBox6.Controls.Add(txtTenDV);
            groupBox6.Controls.Add(label17);
            groupBox6.Controls.Add(txtMaDV);
            groupBox6.Controls.Add(label18);
            groupBox6.Location = new Point(9, 8);
            groupBox6.Margin = new Padding(3, 4, 3, 4);
            groupBox6.Name = "groupBox6";
            groupBox6.Padding = new Padding(3, 4, 3, 4);
            groupBox6.Size = new Size(1051, 217);
            groupBox6.TabIndex = 2;
            groupBox6.TabStop = false;
            groupBox6.Text = "Thông tin dịch vụ";
            // 
            // txtDonViTinh
            // 
            txtDonViTinh.Location = new Point(555, 104);
            txtDonViTinh.Margin = new Padding(3, 4, 3, 4);
            txtDonViTinh.Name = "txtDonViTinh";
            txtDonViTinh.Size = new Size(297, 29);
            txtDonViTinh.TabIndex = 17;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(452, 107);
            label19.Name = "label19";
            label19.Size = new Size(94, 23);
            label19.TabIndex = 16;
            label19.Text = "Đơn vị tính";
            // 
            // txtDonViThucHien
            // 
            txtDonViThucHien.Location = new Point(139, 157);
            txtDonViThucHien.Margin = new Padding(3, 4, 3, 4);
            txtDonViThucHien.Name = "txtDonViThucHien";
            txtDonViThucHien.Size = new Size(297, 29);
            txtDonViThucHien.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 160);
            label8.Name = "label8";
            label8.Size = new Size(110, 23);
            label8.TabIndex = 14;
            label8.Text = "ĐV thực hiện";
            // 
            // btnLamMoiDV
            // 
            btnLamMoiDV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoiDV.Location = new Point(922, 163);
            btnLamMoiDV.Margin = new Padding(3, 4, 3, 4);
            btnLamMoiDV.Name = "btnLamMoiDV";
            btnLamMoiDV.Size = new Size(109, 47);
            btnLamMoiDV.TabIndex = 13;
            btnLamMoiDV.Text = "Làm mới";
            btnLamMoiDV.UseVisualStyleBackColor = true;
            btnLamMoiDV.Click += btnLamMoiDV_Click;
            // 
            // btnXoaDV
            // 
            btnXoaDV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoaDV.Location = new Point(922, 113);
            btnXoaDV.Margin = new Padding(3, 4, 3, 4);
            btnXoaDV.Name = "btnXoaDV";
            btnXoaDV.Size = new Size(109, 47);
            btnXoaDV.TabIndex = 12;
            btnXoaDV.Text = "Xóa";
            btnXoaDV.UseVisualStyleBackColor = true;
            btnXoaDV.Click += btnXoaDV_Click;
            // 
            // btnSuaDV
            // 
            btnSuaDV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSuaDV.Location = new Point(922, 64);
            btnSuaDV.Margin = new Padding(3, 4, 3, 4);
            btnSuaDV.Name = "btnSuaDV";
            btnSuaDV.Size = new Size(109, 47);
            btnSuaDV.TabIndex = 11;
            btnSuaDV.Text = "Sửa";
            btnSuaDV.UseVisualStyleBackColor = true;
            btnSuaDV.Click += btnSuaDV_Click;
            // 
            // btnThemDV
            // 
            btnThemDV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThemDV.Location = new Point(922, 15);
            btnThemDV.Margin = new Padding(3, 4, 3, 4);
            btnThemDV.Name = "btnThemDV";
            btnThemDV.Size = new Size(109, 47);
            btnThemDV.TabIndex = 10;
            btnThemDV.Text = "Thêm";
            btnThemDV.UseVisualStyleBackColor = true;
            btnThemDV.Click += btnThemDV_Click;
            // 
            // txtDonGiaDV
            // 
            txtDonGiaDV.Location = new Point(555, 50);
            txtDonGiaDV.Margin = new Padding(3, 4, 3, 4);
            txtDonGiaDV.Name = "txtDonGiaDV";
            txtDonGiaDV.Size = new Size(297, 29);
            txtDonGiaDV.TabIndex = 6;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(452, 53);
            label16.Name = "label16";
            label16.Size = new Size(70, 23);
            label16.TabIndex = 5;
            label16.Text = "Đơn giá";
            // 
            // txtTenDV
            // 
            txtTenDV.Location = new Point(139, 104);
            txtTenDV.Margin = new Padding(3, 4, 3, 4);
            txtTenDV.Name = "txtTenDV";
            txtTenDV.Size = new Size(297, 29);
            txtTenDV.TabIndex = 3;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(17, 107);
            label17.Name = "label17";
            label17.Size = new Size(96, 23);
            label17.TabIndex = 2;
            label17.Text = "Tên dịch vụ";
            // 
            // txtMaDV
            // 
            txtMaDV.Location = new Point(139, 50);
            txtMaDV.Margin = new Padding(3, 4, 3, 4);
            txtMaDV.Name = "txtMaDV";
            txtMaDV.Size = new Size(297, 29);
            txtMaDV.TabIndex = 1;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(17, 53);
            label18.Name = "label18";
            label18.Size = new Size(94, 23);
            label18.TabIndex = 0;
            label18.Text = "Mã dịch vụ";
            // 
            // tpThongKe
            // 
            tpThongKe.Controls.Add(groupBox8);
            tpThongKe.Controls.Add(groupBox7);
            tpThongKe.Location = new Point(4, 30);
            tpThongKe.Margin = new Padding(3, 4, 3, 4);
            tpThongKe.Name = "tpThongKe";
            tpThongKe.Size = new Size(1071, 741);
            tpThongKe.TabIndex = 3;
            tpThongKe.Text = "Thống kê";
            tpThongKe.UseVisualStyleBackColor = true;
            // 
            // groupBox8
            // 
            groupBox8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox8.Controls.Add(dgvThongKe);
            groupBox8.Location = new Point(9, 189);
            groupBox8.Margin = new Padding(3, 4, 3, 4);
            groupBox8.Name = "groupBox8";
            groupBox8.Padding = new Padding(3, 4, 3, 4);
            groupBox8.Size = new Size(1051, 535);
            groupBox8.TabIndex = 4;
            groupBox8.TabStop = false;
            groupBox8.Text = "Danh sách hóa đơn";
            // 
            // dgvThongKe
            // 
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.AllowUserToDeleteRows = false;
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThongKe.Dock = DockStyle.Fill;
            dgvThongKe.Location = new Point(3, 26);
            dgvThongKe.Margin = new Padding(3, 4, 3, 4);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.ReadOnly = true;
            dgvThongKe.RowHeadersWidth = 51;
            dgvThongKe.RowTemplate.Height = 25;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.Size = new Size(1045, 505);
            dgvThongKe.TabIndex = 0;
            // 
            // groupBox7
            // 
            groupBox7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox7.Controls.Add(btnLamMoiTK);
            groupBox7.Controls.Add(btnSapXepTK);
            groupBox7.Controls.Add(btnInThongKe);
            groupBox7.Controls.Add(btnThongKe);
            groupBox7.Controls.Add(txtTongDoanhThu);
            groupBox7.Controls.Add(label23);
            groupBox7.Controls.Add(dtpDenNgay);
            groupBox7.Controls.Add(label22);
            groupBox7.Controls.Add(dtpTuNgay);
            groupBox7.Controls.Add(label21);
            groupBox7.Controls.Add(label20);
            groupBox7.Location = new Point(9, 8);
            groupBox7.Margin = new Padding(3, 4, 3, 4);
            groupBox7.Name = "groupBox7";
            groupBox7.Padding = new Padding(3, 4, 3, 4);
            groupBox7.Size = new Size(1051, 173);
            groupBox7.TabIndex = 0;
            groupBox7.TabStop = false;
            // 
            // btnLamMoiTK
            // 
            btnLamMoiTK.Location = new Point(602, 117);
            btnLamMoiTK.Margin = new Padding(3, 4, 3, 4);
            btnLamMoiTK.Name = "btnLamMoiTK";
            btnLamMoiTK.Size = new Size(103, 40);
            btnLamMoiTK.TabIndex = 10;
            btnLamMoiTK.Text = "Làm mới";
            btnLamMoiTK.UseVisualStyleBackColor = true;
            btnLamMoiTK.Click += btnLamMoiTK_Click;
            // 
            // btnSapXepTK
            // 
            btnSapXepTK.Enabled = false;
            btnSapXepTK.Location = new Point(480, 117);
            btnSapXepTK.Margin = new Padding(3, 4, 3, 4);
            btnSapXepTK.Name = "btnSapXepTK";
            btnSapXepTK.Size = new Size(103, 40);
            btnSapXepTK.TabIndex = 9;
            btnSapXepTK.Text = "Sắp xếp";
            btnSapXepTK.UseVisualStyleBackColor = true;
            btnSapXepTK.Click += btnSapXepTK_Click;
            // 
            // btnInThongKe
            // 
            btnInThongKe.Enabled = false;
            btnInThongKe.Location = new Point(331, 117);
            btnInThongKe.Margin = new Padding(3, 4, 3, 4);
            btnInThongKe.Name = "btnInThongKe";
            btnInThongKe.Size = new Size(133, 40);
            btnInThongKe.TabIndex = 8;
            btnInThongKe.Text = "In thống kê";
            btnInThongKe.UseVisualStyleBackColor = true;
            btnInThongKe.Click += btnInThongKe_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.Location = new Point(602, 69);
            btnThongKe.Margin = new Padding(3, 4, 3, 4);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(103, 40);
            btnThongKe.TabIndex = 7;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // txtTongDoanhThu
            // 
            txtTongDoanhThu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTongDoanhThu.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtTongDoanhThu.Location = new Point(847, 73);
            txtTongDoanhThu.Margin = new Padding(3, 4, 3, 4);
            txtTongDoanhThu.Name = "txtTongDoanhThu";
            txtTongDoanhThu.ReadOnly = true;
            txtTongDoanhThu.Size = new Size(183, 29);
            txtTongDoanhThu.TabIndex = 6;
            txtTongDoanhThu.Text = "0";
            txtTongDoanhThu.TextAlign = HorizontalAlignment.Right;
            // 
            // label23
            // 
            label23.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label23.AutoSize = true;
            label23.Location = new Point(711, 79);
            label23.Name = "label23";
            label23.Size = new Size(138, 23);
            label23.TabIndex = 5;
            label23.Text = "Tổng doanh thu:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(402, 73);
            dtpDenNgay.Margin = new Padding(3, 4, 3, 4);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(148, 29);
            dtpDenNgay.TabIndex = 4;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(362, 79);
            label22.Name = "label22";
            label22.Size = new Size(39, 23);
            label22.TabIndex = 3;
            label22.Text = "đến";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(207, 73);
            dtpTuNgay.Margin = new Padding(3, 4, 3, 4);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(148, 29);
            dtpTuNgay.TabIndex = 2;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(177, 79);
            label21.Name = "label21";
            label21.Size = new Size(29, 23);
            label21.TabIndex = 1;
            label21.Text = "Từ";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(17, 79);
            label20.Name = "label20";
            label20.Size = new Size(170, 23);
            label20.TabIndex = 0;
            label20.Text = "Thống kê doanh thu:";
            // 
            // frmQuanLy
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1079, 775);
            Controls.Add(tabControlQuanLy);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmQuanLy";
            Text = "Quản lý Hệ thống";
            Load += frmQuanLy_Load;
            tabControlQuanLy.ResumeLayout(false);
            tpPhong.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tpNhanVien.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            tpDichVu.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            tpThongKe.ResumeLayout(false);
            groupBox8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).EndInit();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private TabControl tabControlQuanLy;
        private TabPage tpPhong;
        private GroupBox groupBox1;
        private TabPage tpNhanVien;
        private TabPage tpDichVu;
        private TabPage tpThongKe;
        private GroupBox groupBox2;
        private DataGridView dgvPhong;
        private TextBox txtMaPhong;
        private Label label1;
        private TextBox txtTenPhong;
        private Label label2;
        private Label label3;
        private TextBox txtTrangThaiPhong;
        private Label label4;
        private TextBox txtDonGiaPhong;
        private Label label5;
        private ComboBox cboLoaiPhong;
        private Button btnThemPhong;
        private Button btnSuaPhong;
        private Button btnXoaPhong;
        private Button btnLamMoiPhong;
        private GroupBox groupBox3;
        private DataGridView dgvNhanVien;
        private TextBox txtTimKiemNV;
        private Label label15;
        private GroupBox groupBox4;
        private Button btnLamMoiNV;
        private Button btnXoaNV;
        private Button btnSuaNV;
        private Button btnThemNV;
        private ComboBox cboChucVu;
        private TextBox txtTrangThaiNV;
        private Label label6;
        private Label label7;
        private TextBox txtHoTenNV;
        private Label label9;
        private TextBox txtMaNV;
        private Label label10;
        private TextBox txtCmndNV;
        private Label label11;
        private TextBox txtSdtNV;
        private Label label12;
        private TextBox txtEmailNV;
        private Label label13;
        private TextBox txtMatKhauNV;
        private Label label14;
        private GroupBox groupBox5;
        private DataGridView dgvDichVu;
        private GroupBox groupBox6;
        private TextBox txtDonViThucHien;
        private Label label8;
        private Button btnLamMoiDV;
        private Button btnXoaDV;
        private Button btnSuaDV;
        private Button btnThemDV;
        private TextBox txtDonGiaDV;
        private Label label16;
        private TextBox txtTenDV;
        private Label label17;
        private TextBox txtMaDV;
        private Label label18;
        private TextBox txtDonViTinh;
        private Label label19;
        private GroupBox groupBox7;
        private Label label20;
        private Label label21;
        private DateTimePicker dtpTuNgay;
        private Label label22;
        private DateTimePicker dtpDenNgay;
        private Label label23;
        private TextBox txtTongDoanhThu;
        private Button btnThongKe;
        private GroupBox groupBox8;
        private DataGridView dgvThongKe;
        private Button btnLamMoiTK;
        private Button btnSapXepTK;
        private Button btnInThongKe;
    }
}