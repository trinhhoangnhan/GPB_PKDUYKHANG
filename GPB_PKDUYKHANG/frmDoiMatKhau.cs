using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GPB_PKDUYKHANG
{
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        public static string _strConnectPK;
        SqlConnection conpk;

        public void getConnectStringPK()
        {
            string _sConnection = Uit.it_Conn.getConnectString("ConnectPhkham");
            _strConnectPK = _sConnection;
        }

        public void CnPKham()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = new SqlConnection();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }
        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            CnPKham();
            txtUserID.Text = UserDTO.LoginName;
            txtTenUser.Text = UserDTO.Name;
            txtMatKhau.Focus();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                string UserID = txtUserID.Text;
                string TenUser = txtTenUser.Text;

                string MatKhauMoi = txtMatKhauMoi.Text;
                string MatKhauMoi2 = txtMatKhauMoi2.Text;
                if (MatKhauMoi != MatKhauMoi2)
                {
                    MessageBox.Show("Mật khẩu mới không trùng khớp!");
                    txtMatKhauMoi2.Focus();
                    return;
                }
                MatKhauMoi = Uit.it_Encryt.EncryptMD5(MatKhauMoi, true);
                KQBUS.upd_User(UserID, MatKhauMoi, TenUser, conpk);
                MessageBox.Show("Cập nhật mật khẩu thành công!");
            }
            catch (Exception ex )
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        int mess = 0;
        private void txtMatKhau_Validated(object sender, EventArgs e)
        {
            if(txtMatKhau.Text!="")
            {
                string MatKhau = Uit.it_Encryt.EncryptMD5(txtMatKhau.Text, true);
                string UserID = txtUserID.Text;
                DataTable dt = new DataTable();
                dt = KQBUS.check_User_MK(UserID, MatKhau, conpk);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Mật khẩu không đúng!");
                    txtMatKhau.SelectAll();
                    txtMatKhau.Focus();
                    mess = 1;
                }
            }
        }
    }
}
