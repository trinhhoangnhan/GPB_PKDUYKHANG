using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GPB_PKDUYKHANG
{
    public partial class frmFromMain : Form
    {
        public frmFromMain()
        {
            InitializeComponent();
        }

        string connString = @"";
        SqlConnection sqlConnMain;
        public delegate void DlgSingOut(object sender, Object data);
        public event DlgSingOut SignOutEven;

        private void btnChupHinh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmChupHinh_DS frm = new frmChupHinh_DS();
            frm.Show();
        }

        private void btnTiepNhan_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmTiepNhan frm = new frmTiepNhan();
            frm.Show();
        }

        private void btnPAP_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmKQTeBaoPAP frm = new frmKQTeBaoPAP();
            frm.Show();
        }

        public static string _strConnectPK;
      
        /// <summary>
        /// get thong tin ket noi den database phKham
        /// </summary>
        public void getConnectStringPK()
        {
            string _sConnection = Uit.it_Conn.getConnectString("ConnectPhkham");
            _strConnectPK = _sConnection;
        }

        private void frmFromMain_Load(object sender, EventArgs e)
        {
            getConnectStringPK();
        }

        private void frmMayIn_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_MayIn frm = new frm_MayIn();
            frm.Show();
        }

        private void btnVietTat_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_VietTat frm = new frm_VietTat();
            frm.Show();
        }

        private void btnChupHinh2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmChupHinh_AF frm = new frmChupHinh_AF();
            frm.Show();
        }

        private void btnNhapKQ_ALLinOne_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmKQTeBaoPAP_1024 frm = new frmKQTeBaoPAP_1024();
            frm.Show();
        }

        private void btnTiepNhanAPI_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //frmTiepNhan_API frm = new frmTiepNhan_API();
            //frm.Show();
        }

        private void btnNhapKQFNA_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmKetQuaFNA frm = new frmKetQuaFNA();
            frm.Show();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmDaTiepNhan frm = new frmDaTiepNhan();
            frm.Show();
        }

        private void btnKQGPB_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmKetQuaGPB frm = new frmKetQuaGPB();
            frm.Show();
        }

        private void btnThuLaoKQ_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmBaoCaoThuLao_GPB frm = new frmBaoCaoThuLao_GPB();
            
            frm.Show();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmBaoCaoThuLaoXN frm = new frmBaoCaoThuLaoXN();
            frm.Show();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmUser frm = new frmUser();
            frm.Show();
        }

        private void btnMatKhau_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmDoiMatKhau frm = new frmDoiMatKhau();
            frm.Show();
        }

        private void frmFromMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            this.Close();
            Environment.Exit(1);
        }

        private void frmFromMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(1);
        }

        private void btnThemBSCD_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_ThemBsCD frm = new frm_ThemBsCD();
            frm.Show();
        }

        private void btnThemDVGui_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_ThemDVGui frm = new frm_ThemDVGui();
            frm.Show();
        }
    }
}
