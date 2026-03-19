namespace QuanLyKhachSan.Forms
{
    partial class frmDoiMatKhau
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
            labMatKhauCu = new Label();
            labMatKhauMoi = new Label();
            txtMatKhauCu = new TextBox();
            txtMatKhauMoi = new TextBox();
            btnLuu = new Button();
            btnHuyBo = new Button();
            labXacNhan = new Label();
            txtXacNhan = new TextBox();
            SuspendLayout();
            // 
            // labMatKhauCu
            // 
            labMatKhauCu.AutoSize = true;
            labMatKhauCu.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labMatKhauCu.Location = new Point(101, 96);
            labMatKhauCu.Name = "labMatKhauCu";
            labMatKhauCu.Size = new Size(147, 28);
            labMatKhauCu.TabIndex = 0;
            labMatKhauCu.Text = "Mật khẩu cũ: ";
            // 
            // labMatKhauMoi
            // 
            labMatKhauMoi.AutoSize = true;
            labMatKhauMoi.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labMatKhauMoi.Location = new Point(95, 173);
            labMatKhauMoi.Name = "labMatKhauMoi";
            labMatKhauMoi.Size = new Size(163, 28);
            labMatKhauMoi.TabIndex = 1;
            labMatKhauMoi.Text = "Mật khẩu mới: ";
            // 
            // txtMatKhauCu
            // 
            txtMatKhauCu.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMatKhauCu.Location = new Point(264, 90);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.Size = new Size(357, 34);
            txtMatKhauCu.TabIndex = 2;
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMatKhauMoi.Location = new Point(264, 173);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.Size = new Size(357, 34);
            txtMatKhauMoi.TabIndex = 3;
            txtMatKhauMoi.TextChanged += txtMatKhauMoi_TextChanged;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.Location = new Point(305, 318);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(112, 46);
            btnLuu.TabIndex = 4;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuyBo.Location = new Point(445, 318);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(112, 46);
            btnHuyBo.TabIndex = 5;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // labXacNhan
            // 
            labXacNhan.AutoSize = true;
            labXacNhan.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labXacNhan.Location = new Point(95, 254);
            labXacNhan.Name = "labXacNhan";
            labXacNhan.Size = new Size(116, 28);
            labXacNhan.TabIndex = 6;
            labXacNhan.Text = "Xác nhận: ";
            // 
            // txtXacNhan
            // 
            txtXacNhan.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtXacNhan.Location = new Point(264, 254);
            txtXacNhan.Name = "txtXacNhan";
            txtXacNhan.Size = new Size(357, 34);
            txtXacNhan.TabIndex = 7;
            // 
            // frmDoiMatKhau
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 230, 237);
            ClientSize = new Size(800, 450);
            Controls.Add(txtXacNhan);
            Controls.Add(labXacNhan);
            Controls.Add(btnHuyBo);
            Controls.Add(btnLuu);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(txtMatKhauCu);
            Controls.Add(labMatKhauMoi);
            Controls.Add(labMatKhauCu);
            Name = "frmDoiMatKhau";
            Text = "Đổi mật khẩu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labMatKhauCu;
        private Label labMatKhauMoi;
        private TextBox txtMatKhauCu;
        private TextBox txtMatKhauMoi;
        private Button btnLuu;
        private Button btnHuyBo;
        private Label labXacNhan;
        private TextBox txtXacNhan;
    }
}