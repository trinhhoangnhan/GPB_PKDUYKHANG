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

namespace GPB_PKDUYKHANG
{
    public partial class frmUser : Form
    {
        public frmUser()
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

        private void frmUser_Load(object sender, EventArgs e)
        {
            CnPKham();
            txtUserID.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string UserID = "";
                string MatKhau = "";
                string TenUser = "";

                UserID = txtUserID.Text;
                MatKhau = Uit.it_Encryt.EncryptMD5( txtMatKhau.Text,true);
                TenUser = txtTenUser.Text;

                DataTable dt = new DataTable();
                dt = KQBUS.check_User(UserID, conpk);
                bool rs;
                if (dt.Rows.Count > 0)
                {
                    
                    rs = KQBUS.upd_User(UserID, MatKhau, TenUser, conpk);
                    MessageBox.Show("Cập nhật người dùng thành công");
                }
                else
                {
                    
                    rs = KQBUS.ins_User(UserID, MatKhau, TenUser, conpk);
                    MessageBox.Show("Thêm người dùng thành công");
                }               
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);                
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtUserID_EditValueChanged(object sender, EventArgs e)
        {
            
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            
        }

        private void txtUserID_Validated(object sender, EventArgs e)
        {
            string UserID = "";

            UserID = txtUserID.Text;
            DataTable dt = new DataTable();

            dt = KQBUS.check_User(UserID, conpk);

            if (dt.Rows.Count <= 0)
            {
                btnThem.Text = "Thêm";
                txtMatKhau.Text = "";
                txtMatKhau.Enabled = true;
                txtMatKhau.Focus();                
            }
            else
            {
                btnThem.Text = "Cập nhật";
                
                txtMatKhau.Text = Uit.it_Encryt.DecryptMD5(dt.Rows[0]["MatKhau"].ToString(),true);
                txtMatKhau.Enabled = false;
            }
        }
    }
}
