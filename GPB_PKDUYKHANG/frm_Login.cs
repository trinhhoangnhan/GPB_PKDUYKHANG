using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using BUS;
using DTO;
using System.Diagnostics;
using System.Reflection;
using System.IO;
using System.Threading;
using System.Net;
using System.Net.Mail;
using System.Linq;
using System.Runtime.InteropServices;
using System.IO.Compression;
using DevExpress.Utils.Zip;

namespace GPB_PKDUYKHANG
{
    public partial class frm_Login : DevExpress.XtraEditors.XtraForm
    {
        string _strArr = "";
        public frm_Login()
        {            
            InitializeComponent();
        }
        public frm_Login(string strArr)
        {
            InitializeComponent();
            _strArr = strArr;            
        }

        const int WM_NCHITTEST = 0x84;
        const int HTCLIENT = 0x1;
	    const int HTCAPTION = 0x2;
	 

        protected override void WndProc(ref Message message)
	    {
            base.WndProc(ref message); 
            if (message.Msg == WM_NCHITTEST && (int)message.Result == HTCLIENT)
	                message.Result = (IntPtr)HTCAPTION;
	    }
        frmFromMain frm;
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (KiemTra())
                {   
                    DataTable dt = new DataTable();
                    string sp = "SELECT   "
                        + "	UserID			AS Id "
                        + "	, UserID		AS LoginName  "
                        + "	, TenUser			AS Name "
                        + "FROM "
                        + "	dbo.GPB_User  "
                        +"WHERE "
                        + "	UserID = '" + txtTenDN.Text+"' "
                        + "	AND MatKhau = '" + Uit.it_Encryt.EncryptMD5(txtMatKhau.Text,true)+"' ";

                    dt = Uit.it_SQL.getDataTable(sp, conpk);

                    if (dt.Rows.Count > 0)
                    {
                        UserDTO.Id = dt.Rows[0]["Id"].ToString();
                        UserDTO.LoginName = dt.Rows[0]["LoginName"].ToString();
                        UserDTO.Name = dt.Rows[0]["Name"].ToString();
                        UserDTO.MaDonVi = "D<";
                        UserDTO.TenDonVi = "Khoa Giải Phẫu Bệnh";

                        Hide();
                        
                        frm = new frmFromMain();
                       
                        frm.SignOutEven += new frmFromMain.DlgSingOut(frm_SingOutEven);
                        frm.Show();
                        
                    }
                    else
                    {
                        lblThongBao.Text = "Tên đăng nhập hay mật khẩu không đúng!";
                    }
                }                
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }


        void frm_SingOutEven(object sender, object data)
        {
            int[] arrData = new int[2];
            arrData = (int[])data;
            switch ((int)arrData[0])
            {
                case hensu.OUT:
                    frm.Hide();
                    this.Show();
                    break;
                default://defalt is exit
                    if ((int)arrData[1] == 1)
                    {
                        this.Close();
                    }
                    break;
            }
        }

        private bool KiemTra()
        {
            if (txtTenDN.Text == "")
            {
                txtTenDN.Focus();
                lbThongBao.Text = "Chưa nhập tên đăng nhập .";
                return false;
            }
            if (txtMatKhau.Text == "")
            {
                txtMatKhau.Focus();
                lbThongBao.Text = "Chưa nhập mật khẩu .";
                return false;
            }           
            return true;
        }

        private void frm_Login_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    btnDangNhap_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Đăng nhập không thành công \n"
                    + ex.Message.ToString(), "Thông Báo");  
            }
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
        private void frm_Login_Load(object sender, EventArgs e)
        {
            try
            {
                CnPKham();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message.ToString(), "Thông Báo"); 
            }            
        }

        private void frm_Login_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
            Environment.Exit(1);
        }

        private void frm_Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(1);
        }

    }
}