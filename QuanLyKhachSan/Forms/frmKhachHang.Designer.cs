namespace QuanLyKhachSan.Forms
{
    partial class frmKhachHang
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
            DiaChi = new DataGridViewTextBoxColumn();
            HoVaTen = new DataGridViewTextBoxColumn();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnNhap = new Button();
            lblDiaChi = new Label();
            lblSDT = new Label();
            txtDiaChi = new TextBox();
            txtSDT = new TextBox();
            btnThoat = new Button();
            ID = new DataGridViewTextBoxColumn();
            dataGridView = new DataGridView();
            DienThoai = new DataGridViewTextBoxColumn();
            btnHuybo = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtTenKH = new TextBox();
            lblTenLoaiKH = new Label();
            gpbThongTinKhachHang = new GroupBox();
            btnXoa = new Button();
            gpbDanhSach = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            gpbThongTinKhachHang.SuspendLayout();
            gpbDanhSach.SuspendLayout();
            SuspendLayout();
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.FillWeight = 150.365509F;
            DiaChi.HeaderText = "Địa Chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            // 
            // HoVaTen
            // 
            HoVaTen.DataPropertyName = "HoVaTen";
            HoVaTen.FillWeight = 118.5598F;
            HoVaTen.HeaderText = "Tên Khách Hàng";
            HoVaTen.MinimumWidth = 6;
            HoVaTen.Name = "HoVaTen";
            // 
            // btnXuat
            // 
            btnXuat.ForeColor = Color.Black;
            btnXuat.Location = new Point(958, 109);
            btnXuat.Margin = new Padding(4);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(118, 36);
            btnXuat.TabIndex = 6;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // btnTimKiem
            // 
            btnTimKiem.ForeColor = Color.Black;
            btnTimKiem.Location = new Point(958, 24);
            btnTimKiem.Margin = new Padding(4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(118, 36);
            btnTimKiem.TabIndex = 7;
            btnTimKiem.Text = "Tìm Kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnNhap
            // 
            btnNhap.ForeColor = Color.Black;
            btnNhap.Location = new Point(958, 66);
            btnNhap.Margin = new Padding(4);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(118, 36);
            btnNhap.TabIndex = 12;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(36, 115);
            lblDiaChi.Margin = new Padding(4, 0, 4, 0);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(92, 25);
            lblDiaChi.TabIndex = 11;
            lblDiaChi.Text = "Địa chỉ (*):";
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(36, 77);
            lblSDT.Margin = new Padding(4, 0, 4, 0);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(144, 25);
            lblSDT.TabIndex = 10;
            lblSDT.Text = "Số điện thoại (*):";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(210, 105);
            txtDiaChi.Margin = new Padding(4);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(338, 31);
            txtDiaChi.TabIndex = 9;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(210, 68);
            txtSDT.Margin = new Padding(4);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(338, 31);
            txtSDT.TabIndex = 8;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(830, 109);
            btnThoat.Margin = new Padding(4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(118, 36);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.FillWeight = 24.1228065F;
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
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, HoVaTen, DienThoai, DiaChi });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(4, 28);
            dataGridView.Margin = new Padding(4);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(1082, 281);
            dataGridView.TabIndex = 1;
            // 
            // DienThoai
            // 
            DienThoai.DataPropertyName = "DienThoai";
            DienThoai.FillWeight = 106.951874F;
            DienThoai.HeaderText = "Điện Thoại";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            // 
            // btnHuybo
            // 
            btnHuybo.Location = new Point(705, 109);
            btnHuybo.Margin = new Padding(4);
            btnHuybo.Name = "btnHuybo";
            btnHuybo.Size = new Size(118, 36);
            btnHuybo.TabIndex = 6;
            btnHuybo.Text = "Hủy bỏ";
            btnHuybo.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(830, 66);
            btnLuu.Margin = new Padding(4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(118, 36);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(705, 66);
            btnSua.Margin = new Padding(4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(118, 36);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(580, 66);
            btnThem.Margin = new Padding(4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(118, 36);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // txtTenKH
            // 
            txtTenKH.Location = new Point(210, 25);
            txtTenKH.Margin = new Padding(4);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(729, 31);
            txtTenKH.TabIndex = 1;
            // 
            // lblTenLoaiKH
            // 
            lblTenLoaiKH.AutoSize = true;
            lblTenLoaiKH.Location = new Point(36, 35);
            lblTenLoaiKH.Margin = new Padding(4, 0, 4, 0);
            lblTenLoaiKH.Name = "lblTenLoaiKH";
            lblTenLoaiKH.Size = new Size(161, 25);
            lblTenLoaiKH.TabIndex = 0;
            lblTenLoaiKH.Text = "Tên khách hàng (*):";
            // 
            // gpbThongTinKhachHang
            // 
            gpbThongTinKhachHang.Controls.Add(btnXuat);
            gpbThongTinKhachHang.Controls.Add(btnTimKiem);
            gpbThongTinKhachHang.Controls.Add(btnNhap);
            gpbThongTinKhachHang.Controls.Add(lblDiaChi);
            gpbThongTinKhachHang.Controls.Add(lblSDT);
            gpbThongTinKhachHang.Controls.Add(txtDiaChi);
            gpbThongTinKhachHang.Controls.Add(txtSDT);
            gpbThongTinKhachHang.Controls.Add(btnThoat);
            gpbThongTinKhachHang.Controls.Add(btnHuybo);
            gpbThongTinKhachHang.Controls.Add(btnLuu);
            gpbThongTinKhachHang.Controls.Add(btnXoa);
            gpbThongTinKhachHang.Controls.Add(btnSua);
            gpbThongTinKhachHang.Controls.Add(btnThem);
            gpbThongTinKhachHang.Controls.Add(txtTenKH);
            gpbThongTinKhachHang.Controls.Add(lblTenLoaiKH);
            gpbThongTinKhachHang.Location = new Point(13, 13);
            gpbThongTinKhachHang.Margin = new Padding(4);
            gpbThongTinKhachHang.Name = "gpbThongTinKhachHang";
            gpbThongTinKhachHang.Padding = new Padding(4);
            gpbThongTinKhachHang.Size = new Size(1090, 158);
            gpbThongTinKhachHang.TabIndex = 4;
            gpbThongTinKhachHang.TabStop = false;
            gpbThongTinKhachHang.Text = "Thông tin khách hàng";
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(580, 109);
            btnXoa.Margin = new Padding(4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(118, 36);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // gpbDanhSach
            // 
            gpbDanhSach.Controls.Add(dataGridView);
            gpbDanhSach.Location = new Point(13, 178);
            gpbDanhSach.Margin = new Padding(4);
            gpbDanhSach.Name = "gpbDanhSach";
            gpbDanhSach.Padding = new Padding(4);
            gpbDanhSach.Size = new Size(1090, 313);
            gpbDanhSach.TabIndex = 5;
            gpbDanhSach.TabStop = false;
            gpbDanhSach.Text = "Danh sách khách hàng:";
            // 
            // frmKhachHang
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1115, 508);
            Controls.Add(gpbThongTinKhachHang);
            Controls.Add(gpbDanhSach);
            Name = "frmKhachHang";
            Text = "frmKhachHang";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            gpbThongTinKhachHang.ResumeLayout(false);
            gpbThongTinKhachHang.PerformLayout();
            gpbDanhSach.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn HoVaTen;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
        private Label lblDiaChi;
        private Label lblSDT;
        private TextBox txtDiaChi;
        private TextBox txtSDT;
        private Button btnThoat;
        private DataGridViewTextBoxColumn ID;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn DienThoai;
        private Button btnHuybo;
        private Button btnLuu;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtTenKH;
        private Label lblTenLoaiKH;
        private GroupBox gpbThongTinKhachHang;
        private Button btnXoa;
        private GroupBox gpbDanhSach;
    }
}