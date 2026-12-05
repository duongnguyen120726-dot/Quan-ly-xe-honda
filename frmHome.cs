using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quan_ly_honda
{
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void mnuDangKy_Click(object sender, EventArgs e)
        {
            frmDangKy f = new frmDangKy();
            f.ShowDialog();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            f.ShowDialog();
        }
        private void btnHoaDonBanXe_Click(object sender, EventArgs e)   // tên hàm do VS tự tạo, giữ nguyên
        {
            MoFormCon(new frmHoaDon());
        }
        private void btnPhieuBaoHanh_Click(object sender, EventArgs e)
        {
            var f = new frmPhieuBaoHanh();
            // f.TenNguoiDung = "admin ONDA";   // sau này thay bằng tên người đăng nhập thật
            MoFormCon(f);
        }
        private void btnQuanLyCongNo_Click(object sender, EventArgs e)
        {
            var f = new frmPhieuCongNo();
            // f.TenNguoiDung = "admin ONDA";
            MoFormCon(f);
        }
        private Form formHienTai = null;

        private void MoFormCon(Form formCon)
        {
            
            // Đóng form con đang mở (nếu có)
            if (formHienTai != null)
            {
                formHienTai.Close();
                formHienTai.Dispose();
            }

            formHienTai = formCon;
            formCon.TopLevel = false;                      // biến form thành control con
            formCon.FormBorderStyle = FormBorderStyle.None; // bỏ viền và thanh tiêu đề
            formCon.Dock = DockStyle.Fill;                 // lấp đầy panel

            pnlNoiDung.Controls.Clear();
            pnlNoiDung.Controls.Add(formCon);
            pnlNoiDung.Tag = formCon;
            formCon.BringToFront();
            formCon.Show();
        }
    }
}
