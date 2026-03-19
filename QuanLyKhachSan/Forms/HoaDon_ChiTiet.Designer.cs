namespace QuanLyKhachSan.Forms
{
    partial class HoaDon_ChiTiet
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
            btnLuuHoaDon = new Button();
            btnThoat = new Button();
            btnXoa = new Button();
            btnXacNhanBan = new Button();
            numSoLuongBan = new NumericUpDown();
            numDonGiaBan = new NumericUpDown();
            lblSoLuongBan = new Label();
            lblDonGiaBan = new Label();
            cboSanPham = new ComboBox();
            lblSanPham = new Label();
            ThanhTien = new DataGridViewTextBoxColumn();
            btnInHoaDon = new Button();
            SoLuongBan = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            ID = new DataGridViewTextBoxColumn();
            dataGridView = new DataGridView();
            DonGiaBan = new DataGridViewTextBoxColumn();
            lblGhiChu = new Label();
            txtGhiChuHoaDon = new TextBox();
            cboKhachHang = new ComboBox();
            lblKhachHang = new Label();
            cboNhanVien = new ComboBox();
            lblTenNVLap = new Label();
            gpbThongTinLoai = new GroupBox();
            gpbThongtinchitiethoadon = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            gpbThongTinLoai.SuspendLayout();
            gpbThongtinchitiethoadon.SuspendLayout();
            SuspendLayout();
            // 
            // btnLuuHoaDon
            // 
            btnLuuHoaDon.ForeColor = Color.Blue;
            btnLuuHoaDon.Location = new Point(385, 561);
            btnLuuHoaDon.Margin = new Padding(4);
            btnLuuHoaDon.Name = "btnLuuHoaDon";
            btnLuuHoaDon.Size = new Size(138, 35);
            btnLuuHoaDon.TabIndex = 23;
            btnLuuHoaDon.Text = "Lưu hóa đơn";
            btnLuuHoaDon.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.ForeColor = Color.Red;
            btnThoat.Location = new Point(727, 561);
            btnThoat.Margin = new Padding(4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(138, 35);
            btnThoat.TabIndex = 25;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(1028, 60);
            btnXoa.Margin = new Padding(4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(118, 35);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnXacNhanBan
            // 
            btnXacNhanBan.Location = new Point(882, 60);
            btnXacNhanBan.Margin = new Padding(4);
            btnXacNhanBan.Name = "btnXacNhanBan";
            btnXacNhanBan.Size = new Size(138, 35);
            btnXacNhanBan.TabIndex = 15;
            btnXacNhanBan.Text = "Xác Nhận Bán";
            btnXacNhanBan.UseVisualStyleBackColor = true;
            // 
            // numSoLuongBan
            // 
            numSoLuongBan.Location = new Point(638, 62);
            numSoLuongBan.Margin = new Padding(4);
            numSoLuongBan.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuongBan.Name = "numSoLuongBan";
            numSoLuongBan.Size = new Size(214, 31);
            numSoLuongBan.TabIndex = 14;
            numSoLuongBan.ThousandsSeparator = true;
            // 
            // numDonGiaBan
            // 
            numDonGiaBan.Location = new Point(371, 64);
            numDonGiaBan.Margin = new Padding(4);
            numDonGiaBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGiaBan.Name = "numDonGiaBan";
            numDonGiaBan.Size = new Size(214, 31);
            numDonGiaBan.TabIndex = 13;
            numDonGiaBan.ThousandsSeparator = true;
            // 
            // lblSoLuongBan
            // 
            lblSoLuongBan.AutoSize = true;
            lblSoLuongBan.Location = new Point(639, 35);
            lblSoLuongBan.Margin = new Padding(4, 0, 4, 0);
            lblSoLuongBan.Name = "lblSoLuongBan";
            lblSoLuongBan.Size = new Size(150, 25);
            lblSoLuongBan.TabIndex = 12;
            lblSoLuongBan.Text = "Số Lượng Bán (*):";
            // 
            // lblDonGiaBan
            // 
            lblDonGiaBan.AutoSize = true;
            lblDonGiaBan.Location = new Point(372, 35);
            lblDonGiaBan.Margin = new Padding(4, 0, 4, 0);
            lblDonGiaBan.Name = "lblDonGiaBan";
            lblDonGiaBan.Size = new Size(137, 25);
            lblDonGiaBan.TabIndex = 9;
            lblDonGiaBan.Text = "Đơn Giá Bán (*):";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(35, 62);
            cboSanPham.Margin = new Padding(4);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(298, 33);
            cboSanPham.TabIndex = 8;
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(36, 35);
            lblSanPham.Margin = new Padding(4, 0, 4, 0);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(118, 25);
            lblSanPham.TabIndex = 0;
            lblSanPham.Text = "Sản Phẩm (*):";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Location = new Point(550, 561);
            btnInHoaDon.Margin = new Padding(4);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(138, 35);
            btnInHoaDon.TabIndex = 24;
            btnInHoaDon.Text = "In hóa đơn… ";
            btnInHoaDon.UseVisualStyleBackColor = true;
            // 
            // SoLuongBan
            // 
            SoLuongBan.DataPropertyName = "SoLuongBan";
            SoLuongBan.HeaderText = "Số lượng bán";
            SoLuongBan.MinimumWidth = 6;
            SoLuongBan.Name = "SoLuongBan";
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.FillWeight = 16.04278F;
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, TenSanPham, DonGiaBan, SoLuongBan, ThanhTien });
            dataGridView.Location = new Point(15, 128);
            dataGridView.Margin = new Padding(4);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(1198, 256);
            dataGridView.TabIndex = 17;
            // 
            // DonGiaBan
            // 
            DonGiaBan.DataPropertyName = "DonGiaBan";
            DonGiaBan.HeaderText = "Đơn giá bán";
            DonGiaBan.MinimumWidth = 6;
            DonGiaBan.Name = "DonGiaBan";
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(36, 75);
            lblGhiChu.Margin = new Padding(4, 0, 4, 0);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(155, 25);
            lblGhiChu.TabIndex = 12;
            lblGhiChu.Text = "Ghi Chú Hóa Đơn:";
            // 
            // txtGhiChuHoaDon
            // 
            txtGhiChuHoaDon.Location = new Point(236, 72);
            txtGhiChuHoaDon.Margin = new Padding(4);
            txtGhiChuHoaDon.Name = "txtGhiChuHoaDon";
            txtGhiChuHoaDon.Size = new Size(883, 31);
            txtGhiChuHoaDon.TabIndex = 11;
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(718, 30);
            cboKhachHang.Margin = new Padding(4);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(402, 33);
            cboKhachHang.TabIndex = 10;
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Location = new Point(571, 35);
            lblKhachHang.Margin = new Padding(4, 0, 4, 0);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(134, 25);
            lblKhachHang.TabIndex = 9;
            lblKhachHang.Text = "Khách Hàng (*):";
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(236, 30);
            cboNhanVien.Margin = new Padding(4);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(298, 33);
            cboNhanVien.TabIndex = 8;
            // 
            // lblTenNVLap
            // 
            lblTenNVLap.AutoSize = true;
            lblTenNVLap.Location = new Point(36, 35);
            lblTenNVLap.Margin = new Padding(4, 0, 4, 0);
            lblTenNVLap.Name = "lblTenNVLap";
            lblTenNVLap.Size = new Size(184, 25);
            lblTenNVLap.TabIndex = 0;
            lblTenNVLap.Text = "Tên Nhân Viên Lập (*):";
            // 
            // gpbThongTinLoai
            // 
            gpbThongTinLoai.Controls.Add(lblGhiChu);
            gpbThongTinLoai.Controls.Add(txtGhiChuHoaDon);
            gpbThongTinLoai.Controls.Add(cboKhachHang);
            gpbThongTinLoai.Controls.Add(lblKhachHang);
            gpbThongTinLoai.Controls.Add(cboNhanVien);
            gpbThongTinLoai.Controls.Add(lblTenNVLap);
            gpbThongTinLoai.Location = new Point(13, 13);
            gpbThongTinLoai.Margin = new Padding(4);
            gpbThongTinLoai.Name = "gpbThongTinLoai";
            gpbThongTinLoai.Padding = new Padding(4);
            gpbThongTinLoai.Size = new Size(1212, 129);
            gpbThongTinLoai.TabIndex = 21;
            gpbThongTinLoai.TabStop = false;
            gpbThongTinLoai.Text = "Thông tin hóa đơn";
            // 
            // gpbThongtinchitiethoadon
            // 
            gpbThongtinchitiethoadon.Controls.Add(dataGridView);
            gpbThongtinchitiethoadon.Controls.Add(btnXoa);
            gpbThongtinchitiethoadon.Controls.Add(btnXacNhanBan);
            gpbThongtinchitiethoadon.Controls.Add(numSoLuongBan);
            gpbThongtinchitiethoadon.Controls.Add(numDonGiaBan);
            gpbThongtinchitiethoadon.Controls.Add(lblSoLuongBan);
            gpbThongtinchitiethoadon.Controls.Add(lblDonGiaBan);
            gpbThongtinchitiethoadon.Controls.Add(cboSanPham);
            gpbThongtinchitiethoadon.Controls.Add(lblSanPham);
            gpbThongtinchitiethoadon.Location = new Point(13, 149);
            gpbThongtinchitiethoadon.Margin = new Padding(4);
            gpbThongtinchitiethoadon.Name = "gpbThongtinchitiethoadon";
            gpbThongtinchitiethoadon.Padding = new Padding(4);
            gpbThongtinchitiethoadon.Size = new Size(1212, 404);
            gpbThongtinchitiethoadon.TabIndex = 22;
            gpbThongtinchitiethoadon.TabStop = false;
            gpbThongtinchitiethoadon.Text = "Thông tin chi tiết hóa đơn";
            // 
            // HoaDon_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1244, 605);
            Controls.Add(btnLuuHoaDon);
            Controls.Add(btnThoat);
            Controls.Add(btnInHoaDon);
            Controls.Add(gpbThongTinLoai);
            Controls.Add(gpbThongtinchitiethoadon);
            Name = "HoaDon_ChiTiet";
            Text = "HoaDon_ChiTiet";
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            gpbThongTinLoai.ResumeLayout(false);
            gpbThongTinLoai.PerformLayout();
            gpbThongtinchitiethoadon.ResumeLayout(false);
            gpbThongtinchitiethoadon.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLuuHoaDon;
        private Button btnThoat;
        private Button btnXoa;
        private Button btnXacNhanBan;
        private NumericUpDown numSoLuongBan;
        private NumericUpDown numDonGiaBan;
        private Label lblSoLuongBan;
        private Label lblDonGiaBan;
        private ComboBox cboSanPham;
        private Label lblSanPham;
        private DataGridViewTextBoxColumn ThanhTien;
        private Button btnInHoaDon;
        private DataGridViewTextBoxColumn SoLuongBan;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn ID;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn DonGiaBan;
        private Label lblGhiChu;
        private TextBox txtGhiChuHoaDon;
        private ComboBox cboKhachHang;
        private Label lblKhachHang;
        private ComboBox cboNhanVien;
        private Label lblTenNVLap;
        private GroupBox gpbThongTinLoai;
        private GroupBox gpbThongtinchitiethoadon;
    }
}