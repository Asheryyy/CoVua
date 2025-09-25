using form2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using form4;
using form5;
using form3;


namespace covua
{
    public partial class frmGiaoDienDangNhap : Form
    {
        public frmGiaoDienDangNhap()
        {
            InitializeComponent();
        }

        private void lblĐNhap_Click(object sender, EventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void txtTK_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkNho_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNho.Checked)
            {
                Properties.Settings.Default.Username = txtTK.Text;
                Properties.Settings.Default.Password = txtMK.Text;
                Properties.Settings.Default.Save();
            }
        }

        private void btnĐN_Click(object sender, EventArgs e)
        {
            if(txtTK.Text == "admin" && txtMK.Text == "admin")
            {
                MessageBox.Show("Đăng nhập thành công");
                this.Hide();
                frmCheDo frm = new frmCheDo();
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
            }
        }

        private void btnĐK_Click(object sender, EventArgs e)
        {
            frmDK frm = new frmDK();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void btnQMK_Click(object sender, EventArgs e)
        {
            frmQuenMk frm = new frmQuenMk();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }
    }
}
