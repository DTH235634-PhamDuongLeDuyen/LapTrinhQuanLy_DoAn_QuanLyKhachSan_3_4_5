namespace QuanLyKhachSan.Forms
{
    partial class frmBaoCaoDoanhThu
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
            DateTimeBatDau = new DateTimePicker();
            labNgayBatDau = new Label();
            labNgayKetThuc = new Label();
            DateTimeKetThuc = new DateTimePicker();
            btnThongKe = new Button();
            labTongTien = new Label();
            dgvBaoCao = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
            SuspendLayout();
            // 
            // DateTimeBatDau
            // 
            DateTimeBatDau.Format = DateTimePickerFormat.Custom;
            DateTimeBatDau.Location = new Point(189, 20);
            DateTimeBatDau.Name = "DateTimeBatDau";
            DateTimeBatDau.Size = new Size(152, 31);
            DateTimeBatDau.TabIndex = 0;
            // 
            // labNgayBatDau
            // 
            labNgayBatDau.AutoSize = true;
            labNgayBatDau.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labNgayBatDau.Location = new Point(83, 20);
            labNgayBatDau.Name = "labNgayBatDau";
            labNgayBatDau.Size = new Size(100, 28);
            labNgayBatDau.TabIndex = 1;
            labNgayBatDau.Text = "Từ ngày: ";
            // 
            // labNgayKetThuc
            // 
            labNgayKetThuc.AutoSize = true;
            labNgayKetThuc.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labNgayKetThuc.Location = new Point(347, 20);
            labNgayKetThuc.Name = "labNgayKetThuc";
            labNgayKetThuc.Size = new Size(113, 28);
            labNgayKetThuc.TabIndex = 2;
            labNgayKetThuc.Text = "Đến ngày: ";
            // 
            // DateTimeKetThuc
            // 
            DateTimeKetThuc.Format = DateTimePickerFormat.Custom;
            DateTimeKetThuc.Location = new Point(466, 20);
            DateTimeKetThuc.Name = "DateTimeKetThuc";
            DateTimeKetThuc.Size = new Size(152, 31);
            DateTimeKetThuc.TabIndex = 3;
            // 
            // btnThongKe
            // 
            btnThongKe.Location = new Point(676, 20);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(112, 34);
            btnThongKe.TabIndex = 7;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // labTongTien
            // 
            labTongTien.AutoSize = true;
            labTongTien.Location = new Point(325, 375);
            labTongTien.Name = "labTongTien";
            labTongTien.Size = new Size(0, 25);
            labTongTien.TabIndex = 8;
            // 
            // dgvBaoCao
            // 
            dgvBaoCao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBaoCao.Location = new Point(12, 73);
            dgvBaoCao.Name = "dgvBaoCao";
            dgvBaoCao.RowHeadersWidth = 62;
            dgvBaoCao.Size = new Size(861, 225);
            dgvBaoCao.TabIndex = 9;
            // 
            // frmBaoCaoDoanhThu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 230, 237);
            ClientSize = new Size(885, 450);
            Controls.Add(dgvBaoCao);
            Controls.Add(labTongTien);
            Controls.Add(btnThongKe);
            Controls.Add(DateTimeKetThuc);
            Controls.Add(labNgayKetThuc);
            Controls.Add(labNgayBatDau);
            Controls.Add(DateTimeBatDau);
            Name = "frmBaoCaoDoanhThu";
            Text = "Báo cáo doanh thu";
            Load += frmBaoCaoDoanhThu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker DateTimeBatDau;
        private Label labNgayBatDau;
        private Label labNgayKetThuc;
        private DataGridView dataGridView1;
        private DateTimePicker DateTimeKetThuc;
        private Button btnLocKetQua;
        private Button btnThongKe;
        private Label labTongTien;
        private DataGridView dgvBaoCao;
    }
}