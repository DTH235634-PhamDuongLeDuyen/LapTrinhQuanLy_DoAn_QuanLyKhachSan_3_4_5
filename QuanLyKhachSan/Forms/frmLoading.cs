using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyKhachSan.Forms
{
    public partial class frmLoading : Form
    {
        private System.Windows.Forms.Timer timer;

        public frmLoading()
        {
            InitializeComponent();

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 200; // 200ms, tick nhanh để tăng progress
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Ví dụ: tăng progress bar
            progressBar.Value += 10;

            if (progressBar.Value >= 100)
            {
                timer.Stop();
                this.Close(); // đóng form loading
            }
        }
    }
}