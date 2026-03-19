namespace QuanLyKhachSan.Forms
{
    partial class frmSplash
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSplash));
            labName = new Label();
            SuspendLayout();
            // 
            // labName
            // 
            labName.BackColor = Color.Transparent;
            labName.Font = new Font("Broadway", 40F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labName.ForeColor = Color.FromArgb(207, 116, 134);
            labName.Location = new Point(331, 55);
            labName.Name = "labName";
            labName.Size = new Size(457, 377);
            labName.TabIndex = 8;
            labName.Text = "QUẢN LÝ KHÁCH SẠN LOOPY";
            labName.TextAlign = ContentAlignment.MiddleCenter;
            labName.Click += labName_Click;
            // 
            // frmSplash
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(labName);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmSplash";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Khách Sạn";
            TopMost = true;
            Load += frmSplash_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label labName;
    }
}