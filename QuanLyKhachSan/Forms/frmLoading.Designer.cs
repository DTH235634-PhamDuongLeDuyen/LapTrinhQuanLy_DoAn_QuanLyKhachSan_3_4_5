namespace QuanLyKhachSan.Forms
{
    partial class frmLoading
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLoading));
            progressBar = new ProgressBar();
            labCho = new Label();
            SuspendLayout();
            // 
            // progressBar
            // 
            progressBar.Location = new Point(335, 157);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(150, 34);
            progressBar.TabIndex = 0;
            // 
            // labCho
            // 
            labCho.AutoSize = true;
            labCho.BackColor = Color.Transparent;
            labCho.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labCho.Location = new Point(322, 126);
            labCho.Name = "labCho";
            labCho.Size = new Size(181, 28);
            labCho.TabIndex = 1;
            labCho.Text = "Xin vui lòng chờ!";
            // 
            // frmLoading
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 230, 237);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(labCho);
            Controls.Add(progressBar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLoading";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmLoading";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBar;
        private Label labCho;
    }
}