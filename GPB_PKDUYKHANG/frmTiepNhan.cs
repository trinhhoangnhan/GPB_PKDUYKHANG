using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Grid;
using System.Diagnostics;
using DTO;
using BUS;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using DevExpress.XtraEditors;

namespace GPB_PKDUYKHANG
{
    public partial class frmTiepNhan : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public frmTiepNhan()
        {
            InitializeComponent();
            initControl(this);          
        }

        public frmTiepNhan(int sel)
        {
            InitializeComponent();
            initControl(this);           
            select = sel;
        }
        private int select;     
        private static string strPathHinh = "";
        private bool firtLoad = true;//flag danh dau lau dau tien load len
        private int[] dataRes = new int[3];
        int maxSoXanh;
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

        public void getPathStrHinh()
        {
            string _sConnection = Uit.it_Conn.getConnectString("pathStrHinh");
            strPathHinh = _sConnection;
        }

        private void initControl(Control ctrl)
        {
            // Bỏ qua điều kiểm trừ khi nó là TextBox.
            if (ctrl.Tag == "text")
            {
                ctrl.Text = "";
            }

            // Xử lý các điều kiểm một cách đệ quy.
            // Điều này cần thiết khi có một điều kiểm chứa nhiều 
            // điều kiểm khác (ví dụ, khi bạn sử dụng Panel, 
            // GroupBox, hoặc điều kiểm container nào khác).
            foreach (Control ctrlChild in ctrl.Controls)
            {
                initControl(ctrlChild);
            }
        }

        /// <summary>
        /// Get danh sach benh nhan theo loai benh nhan 
        /// va tinh trang da xac nhan hay chua
        /// </summary>
        /// <param name="nLoaiBN">
        /// 1: ngoai tru; 
        /// 2: noi tru; 
        /// 3: mien giam; 
        /// 4: chuong trinh; 
        /// 5: ksk
        /// </param>
        /// <param name="bTinhTrang">1: da xac nhan; 2: chua xac nhan <param>
        /// <returns>dtKQ: sanh sach benh nhan</returns>
        private DataTable getDSBenhNhan(int nLoaiBN, int bTinhTrang)
        {
            DataTable dtKQ = new DataTable();
            GetThongTinSearchDTO tt = new GetThongTinSearchDTO();
            tt.STuNgay = DateTime.Parse(datTuNgay.EditValue.ToString()).ToString("yyyyMMdd");
            tt.SDenNgay = DateTime.Parse(datDenNgay.EditValue.ToString()).ToString("yyyyMMdd");
            tt.SDichVu = "";//hensu.DVcode;            
            tt.BTinhTrang = bTinhTrang;
            int tinhTrang = Uit.it_Parse.ToInteger(2);
            if (tinhTrang == 2)//da xac nhan
            {
                dtKQ = GetThongTinSearchBUS.GetDSDaXacNhan(tt.STuNgay, tt.SDenNgay
                                                            , nLoaiBN, 0, conpk);
            }
            else//da co kq
            {
                dtKQ = GetThongTinSearchBUS.GetDSDaXacNhan(tt.STuNgay, tt.SDenNgay
                                                            , nLoaiBN, 1, conpk);
            }
            return dtKQ;
        }

        DataRow drForcus;
        public TTXacNhanDTO setDataXacNhan()
        {
            TTXacNhanDTO xn = new TTXacNhanDTO();
            
            xn.SoHS     = Uit.it_SQL.ToSQLString(txtSoHS.Text, false);
            xn.SoBN     = Uit.it_SQL.ToSQLString(txtSoBN.Text, false);
            xn.SoNV     = Uit.it_SQL.ToSQLString(txtSoNVien.Text, false);
            xn.LoaiBN   = Uit.it_SQL.ToSQLString(graLoaiBenhNhan.EditValue.ToString(), false);
            xn.HoTen    = Uit.it_SQL.ToSQLString_Uni(txtHoTen.Text, false);
            xn.NamSinh  = Uit.it_SQL.ToSQLNum(txtTuoi.Text);
            xn.Tuoi     = Uit.it_SQL.ToSQLNum(txtTuoi.Text);
            xn.Gioi     = Uit.it_SQL.ToSQLString(radGioiTinh.EditValue, false);
            xn.Nghe     = Uit.it_SQL.ToSQLString("-", false);
            xn.Diachi   = Uit.it_SQL.ToSQLString_Uni(txtdiachi.Text, false);

            xn.Slg          = Uit.it_SQL.ToSQLNum(txtSlgMau.Text);
            xn.NgayDongTien = Uit.it_SQL.ToSQLDate(DateTime.Now, false);
            DateTime date   = (DateTime)datNgayLayMau.EditValue;
            xn.NgayLayMau   = Uit.it_SQL.ToSQLString(date.ToString("yyyy-MM-dd"), false);
            date = (DateTime)datNgayNhanMau.EditValue;
            xn.NgayNhan     = Uit.it_SQL.ToSQLString(date.ToString("yyyy-MM-dd"), false);

            xn.ChuanDoan    = Uit.it_SQL.ToSQLString_Uni(txtChuanDoan.Text, true);

            xn.ChatBP       = Uit.it_SQL.ToSQLString_Uni(txtChatBP.Text, false);

            xn.TenDViChiDinh    = Uit.it_SQL.ToSQLString_Uni(comDVChiDinh.Text, false);
            xn.DViChiDinh       = Uit.it_SQL.ToSQLString(comDVChiDinh.EditValue, false);

            xn.PTVien       = Uit.it_SQL.ToSQLString(comPTV.EditValue, false);

            xn.IDBacSiCD    = Uit.it_SQL.ToSQLNum(0);

            xn.IDDViGuiMau  = Uit.it_SQL.ToSQLString_Uni(comDVGuiMau.EditValue.ToString(), false);

            xn.SoTien       = Uit.it_SQL.ToSQLNum(lblDonGia.Text);

            xn.SoTieuBan    = Uit.it_SQL.ToSQLString(txtSoTieuBan.Text, false);
            xn.DVuCode      = Uit.it_SQL.ToSQLString(lblDVCode.Text, false);// hensu.DVcode;
            xn.IDDviTHien   = Uit.it_SQL.ToSQLString(hensu.DVThucHien, false);
            xn.DienThoai    = Uit.it_SQL.ToSQLString(txtSoDT.Text, false);
            xn.NgayGioCDMau = Uit.it_SQL.ToSQLString(txtNgayGioCoDinh.Text, false);

            if (txtSlgMau.Text != "")
            {
                xn.SlgMau = Uit.it_SQL.ToSQLNum(txtSlgMau.Text);
            }
            else
            {
                xn.SlgMau = Uit.it_SQL.ToSQLNum(1);
            }

            if (comDDCoDinh.EditValue != "")
            {
                xn.DDCoDinhMau = Uit.it_SQL.ToSQLNum(comDDCoDinh.EditValue);
            }
            else
            {
                xn.DDCoDinhMau = Uit.it_SQL.ToSQLNum(0);
            }
            xn.PPMo = Uit.it_SQL.ToSQLString(comPPMo.EditValue);
            xn.Slg = Uit.it_SQL.ToSQLNum(1);
            xn.Lanmo = Uit.it_SQL.ToSQLNum(1);
            xn.Nghe = Uit.it_SQL.ToSQLString("-", true);
            xn.NgayChiDinh = "NULL";
           
            return xn;
        }

        public string Right(string value, int length)
        {
            return value.Substring(value.Length - length);
        }

        public void TaoSo()
        {           
            int nam = int.Parse(Right(DateTime.Today.Year.ToString(), 2));
            int thang = DateTime.Today.Month;
            string sox = "";
            DataTable dtMax = TTXacNhanBUS.GetMax(hensu.SoXanh, nam, thang, conpk);
            if (dtMax != null)
            {
                if (dtMax.Rows.Count > 0)
                {
                    maxSoXanh = int.Parse(dtMax.Rows[0]["SoMax"].ToString()) + 1;
                    sox = dtMax.Rows[0]["Thang"].ToString()
                        + "." + maxSoXanh.ToString("0000");
                }
                else
                {
                    maxSoXanh = 1;
                    sox = thang.ToString("00") + "." + maxSoXanh.ToString("0000");
                }
            }
           
        }

        /// <summary>
        /// frmMain_Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmMain_Load(object sender, EventArgs e)
        {
            CnPKham();
           
            //set ngay thang nam
            datTuNgay.DateTime = DateTime.Now.Date;
            datDenNgay.DateTime = DateTime.Now.Date;
            radGioiTinh.EditValue = 0;
            DataTable dtDV = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comDVChiDinh.Properties.DataSource = dtDV;
            comDVGuiMau.Properties.DataSource = dtDV;

            comDDCoDinh.Properties.DataSource   = GetThongTinSearchBUS.GetMDDungDichCD(conpk);
            comDichVu.Properties.DataSource     = GetThongTinSearchBUS.GetDMDichVu(conpk);
            graLoaiBenhNhan.SelectedIndex = 0;
            comPTV.Properties.DataSource = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk);
            comPPMo.Properties.DataSource =  GetThongTinSearchBUS.SearchPPMo(conpk);

            datNgayLayMau.DateTime = DateTime.Now.Date;
            datNgayNhanMau.DateTime = DateTime.Now.Date;
            //radTinhTrang.EditValue = select;
            //radTinhTrang.SelectedIndex = select-1;

            //if (int.Parse(graLoaiBenhNhan.EditValue.ToString()) == 2)
            //{
            //    griddsBenhNhan.Columns[0].Visible = false;
            //    griddsBenhNhan.Columns[1].Visible = false;
            //}

            firtLoad = false;
        }

        void frm_thoatEven(object sender, object data)
        {
            dataRes = (int[])data;
            if ((int)dataRes[0] == 1)
            {
                lblKQ1.Text = "true";
            }
            else if ((int)dataRes[0] == 2)
            {
                lblKQ2.Text = "true";
            }
            else
            {
                lblKQ1.Text = "false";
                lblKQ2.Text = "false";
            }
            if ((int)dataRes[1] == 1)
            {
                lblReload.Text = "true";
                ReLoadForm(sender);
            }
        }
        
        private void btnThoat_Click(object sender, EventArgs e)
        {
            //Uit.it_Conn.disConnect();
            this.Close();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            DataTable dtKQ = new DataTable();
            CnPKham();

            int loaiBenh = (int)graLoaiBenhNhan.EditValue;
            int tinhTrang = 2;
            //get danh sach benh nhan          
            dtKQ = getDSBenhNhan(loaiBenh, tinhTrang);
            gridMain.DataSource = dtKQ;
            //         
        }

        bool checkXacNhan()
        {
            bool rs = true;
            //
            if ((string)txtSoTieuBan.Text == "")
            {
                dxErrorProvider1.SetError(txtSoTieuBan, "Xin hãy chọn dịch vụ!");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            //if ((string)comDVGuiMau.EditValue == "")
            //{
            //    dxErrorProvider1.SetError(comDVGuiMau, "Xin hãy chọn đơn vị gửi mẩu");
            //    return false;
            //}
            //else
            //{
            //    dxErrorProvider1.ClearErrors();
            //    rs &= true;
            //}

            if ((string)txtSoHS.Text == "")
            {
                dxErrorProvider1.SetError(txtSoHS, "Xin hãy nhập mã bệnh nhân");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)txtSoBN.Text == "")
            {
                dxErrorProvider1.SetError(txtSoBN, "Xin hãy nhập số biên lai");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)txtChuanDoan.Text == "")
            {
                dxErrorProvider1.SetError(txtChuanDoan, "Xin hãy nhập chẩn đoán");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            //if ((string)txtChatBP.Text == "")
            //{
            //    dxErrorProvider1.SetError(txtChatBP, "Xin hãy nhập chất bệnh phẩm");
            //    return false;
            //}
            //else
            //{
            //    dxErrorProvider1.ClearErrors();
            //    rs &= true;
            //}

            if ((string)txtSlgMau.Text == "")
            {
                dxErrorProvider1.SetError(txtSlgMau, "Xin hãy nhập số lượng mẫu");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)comDichVu.EditValue == "")
            {
                dxErrorProvider1.SetError(comDichVu, "Xin hãy nhập số lượng mẫu");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            //if ((string)comDVGuiMau.EditValue == "")
            //{
            //    dxErrorProvider1.SetError(comDVGuiMau, "Xin hãy chọn đơn vị lấy mẫu");
            //    return false;
            //}
            //else
            //{
            //    dxErrorProvider1.ClearErrors();
            //    rs &= true;
            //}

            if (Uit.it_Parse.ToString(comDDCoDinh.EditValue) == "")
            {
                dxErrorProvider1.SetError(comDDCoDinh, "Xin hãy chọn dung dịch cố định mẫu");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            } 

            return rs;
        }

        /// <summary>
        /// Ham tao so tieu ban cho cac chung tu theo quy uoc:
        /// GPB: Byy-xxxxx; PAP: Pyy-xxxxx; 
        /// FNA: Cyy-xxxxx; Cat Lanh: FSyy-xxxx;
        /// </summary>
        /// <param name="loaiSo">FS = 3;GPB = 4;PAP = 5;FNA = 6;</param>
        /// <param name="leng">Cat lanh = 4; GPB,PAP,FNA: 5</param>
        /// <returns>chuoi so tieu ban thoe quy uoc tren</returns>
        public string TaoSoTB(int loaiSo, int leng)
        {
            int soTB = 0;
            int nam = int.Parse(Right(DateTime.Today.Year.ToString(), 2));
            int thang = 0;
            string sox = "";
            string ssoTB = "";
            DataTable dtMax = TTXacNhanBUS.GetMax(loaiSo, nam, thang, conpk);
            if (dtMax != null)
            {
                if (dtMax.Rows.Count > 0)
                {
                    soTB = int.Parse(dtMax.Rows[0]["SoMax"].ToString()) + 1;
                    
                    if(leng==4)
                        ssoTB = soTB.ToString("0000");
                    else
                        ssoTB = soTB.ToString("00000");
                    sox = dtMax.Rows[0]["KyHieu"].ToString()
                        + dtMax.Rows[0]["Nam"].ToString()
                        +"-" + ssoTB;
                }
                else
                {
                    dtMax = TTXacNhanBUS.GetMax(loaiSo, nam-1, thang, conpk);
                    soTB = 1;
                    if (leng == 4)
                        ssoTB = soTB.ToString("0000");
                    else
                        ssoTB = soTB.ToString("00000");
                    sox = dtMax.Rows[0]["KyHieu"].ToString()
                        + nam + "-" + ssoTB;
                }
            }
            return sox;
        }
        
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {               
                if (checkXacNhan() == false)
                    return;
                TTXacNhanDTO xn = new TTXacNhanDTO();
                xn = setDataXacNhan();
                string MaDonVi = DTO.UserDTO.MaDonVi;
                int LoaiBN = int.Parse(graLoaiBenhNhan.EditValue.ToString());
                
                if (TTXacNhanBUS.InsertDaXacNhan(xn, conpk))
                {                 
                    //update max so tieu ban
                    int loaiSTB = 0;
                    loaiSTB = int.Parse(txtLoaiBenhPham.Text);
                    int maxTB = 0;
                    if (loaiSTB == 3)
                    {
                        maxTB = int.Parse(Right(txtSoTieuBan.Text, hensu.LengSoCatLanh));
                    }
                    else
                    {
                        maxTB = int.Parse(Right(txtSoTieuBan.Text, hensu.LengTeBao));
                    }

                    //update so tieu ban
                    int nam = int.Parse(Right(DateTime.Today.Year.ToString(), 2));
                    int thang = DateTime.Today.Month;
                    TTXacNhanBUS.UpdateMax(loaiSTB, nam, thang, maxTB, conpk);
                }
                txtSoTieuBan.Enabled = false;
                btnTim_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void radTinhTrang_SelectedIndexChanged(object sender, EventArgs e)
        { 
            //int tt = int.Parse(radTinhTrang.EditValue.ToString());
            //switch (tt )
            //{
            //    case 1:
            //        //btnXacNhan.Enabled = true;
            //        comDVLayMau.Enabled = true;
            //        if (!firtLoad)
            //        {
            //            griddsBenhNhan.Columns[0].Visible = false;
            //            griddsBenhNhan.Columns[1].Visible = false;
            //        }
            //        break;
            //    case 2:                  
            //        //btnXacNhan.Enabled = false;
            //        //comDVLayMau.Enabled = false;
            //        if (!firtLoad)
            //        {
            //            griddsBenhNhan.Columns[0].Visible = true;
            //            griddsBenhNhan.Columns[1].Visible = true;
            //        }
            //        break;
            //    case 3:
            //        //btnXacNhan.Enabled = false;
            //        //comDVLayMau.Enabled = false;
            //        //griddsBenhNhan.Columns["cloSoXanh"].Visible = true;
            //        break;
            //}            
           
            //if (firtLoad == false)
            //    btnTim_Click(sender, e);
        }

        private void gridMain_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow dr;
                dr = griddsBenhNhan.GetDataRow(griddsBenhNhan.FocusedRowHandle);
                if (dr != null)
                {
                    //set value to information panel
                    txtSoHS.Text        = dr["sohs"].ToString();
                    txtSoBN.Text        = dr["sobn"].ToString();
                    string dvcode       = dr["dvucode"].ToString();
                    txtHoTen.Text       = dr["hoten"].ToString();
                    txtTuoi.Text        = dr["namsinh"].ToString()
                                        + "(" + dr["tuoi"].ToString() + " Tuổi)";
                    lblNam.Text         = dr["namsinh"].ToString();
                    lblGioi.Text        = dr["gioi"].ToString();
                    txtNamSinh.Text     = dr["namsinh"].ToString() 
                                        + "(" + dr["tuoi"].ToString() + " Tuổi)";
                    txtSlgMau.Text      = dr["SoluongBP"].ToString(); 
                    txtSoNVien.Text     = dr["sonhapvien"].ToString();
                    txtdiachi.Text      = dr["diachi"].ToString();
                    txtChatBP.Text      = dr["chatbp"].ToString();
                    if (dr["ngaylaymau"].ToString() != "")
                    {
                        datNgayLayMau.EditValue =
                            DateTime.Parse(dr["ngaylaymau"].ToString()).ToString("yyyy-MM-dd HH:mm");
                    }
                    else
                    {
                        datNgayLayMau.EditValue = DateTime.Now;
                    }

                    txtSoDT.Text            = dr["DienThoai"].ToString();
                    lblngaygui.Text         = dr["ngaynhan"].ToString();
                    lblngaylay.Text         = dr["ngaylaymau"].ToString();
                    comDVGuiMau.EditValue   = dr["IDDViGuiMau"].ToString();
                    comPTV.EditValue        = dr["ptvid"].ToString();
                    comDDCoDinh.EditValue   = dr["IDdungdichcd"].ToString();
                    txtSoTieuBan.Text       = dr["SoTieuBan"].ToString(); 
                    comDVChiDinh.Text       = dr["madonvi"].ToString();
                    txtChuanDoan.Text       = dr["chandoan"].ToString();
                    txtSoTieuBan.Text       = dr["SoTieuBan"].ToString();
                    comDichVu.Text          = dr["SoTieuBan"].ToString();
                    btnXacNhan.Enabled      = false;
                    comPPMo.EditValue       = dr["ppmoid"].ToString();
                }                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void gridMain_KeyUp(object sender, KeyEventArgs e)
        {
            gridMain_Click( sender,  e);
        }

        private void ReLoadForm(object sender)
        {
            EventArgs e = new EventArgs ();
            if (lblReload.Text == "true")
            {
                btnTim_Click(sender, e);
            }
        }

        private void lblReload_TextChanged(object sender, EventArgs e)
        {
            if (lblReload.Text == "true")
            {
                btnTim_Click(sender, e);
            }
        }

        private void lblReload_Validated(object sender, EventArgs e)
        {
            if (lblReload.Text == "true")
            {
                btnTim_Click(sender, e);
            }
        }

        public static void DanhSoThuTu(RowIndicatorCustomDrawEventArgs e)
        {
            if (e.Info.IsRowIndicator)
            {
                if (e.RowHandle < 0)
                    e.Info.DisplayText = "";
                else
                    e.Info.DisplayText = (e.RowHandle + 1).ToString();
            }
            else
            {
                e.Info.DisplayText = "STT";
            }
            e.Info.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        }

        private void griddsBenhNhan_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            DanhSoThuTu(e);
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            txtSoTieuBan.Enabled = true;
        }

        private void btnNhapTin_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow dr;
                dr = griddsBenhNhan.GetDataRow(griddsBenhNhan.FocusedRowHandle);
                if (dr == null)
                {
                    return;
                }
                if (checkXacNhan() == false)
                    return;
                TTXacNhanDTO xn = new TTXacNhanDTO();
                xn = setDataXacNhan();
                if (TTXacNhanBUS.InsertDaXacNhan(xn, conpk))
                {
                    ////update process
                    //int nLoaiBN = int.Parse(graLoaiBenhNhan.EditValue.ToString());
                    //TTXacNhanBUS.UpdateProcess(xn.SoBN, xn.SoHS, xn.SoNV
                    //                           , xn.DVuCode, true, nLoaiBN, conpk, UserDTO.MaDonVi);
                 
                    //update max so tieu ban
                    int loaiSTB = 0;
                    loaiSTB = int.Parse(txtLoaiBenhPham.Text);
                    int maxTB = 0;
                    if (loaiSTB == 3)
                    {
                        maxTB = int.Parse(Right(txtSoTieuBan.Text, hensu.LengSoCatLanh));
                    }
                    else
                    {
                        maxTB = int.Parse(Right(txtSoTieuBan.Text, hensu.LengTeBao));
                    }
                    int nam = int.Parse(Right(DateTime.Today.Year.ToString(), 2));
                    int thang = DateTime.Today.Month;
                    TTXacNhanBUS.UpdateMax(loaiSTB, nam, thang, maxTB, conpk);
                }
                txtSoTieuBan.Enabled = false;
                btnTim_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void graLoaiBenhNhan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (graLoaiBenhNhan.EditValue.ToString() == "2")
            {
                lblNgayTao.Visible = true;
                lblNgayTaotime.Visible = true;
            }
            else
            {
                lblNgayTao.Visible = false;
                lblNgayTaotime.Visible = false;
            }
        }

        private void btnNhapKetQua_Click(object sender, EventArgs e)
        {

        }

        void CreSoTieuBan()
        {
            // tao so tieu ban(So Do)                        
            string SoTieuBan = "";
            txtmaxTB.Text = "0";
            string dvcode = comDichVu.EditValue.ToString();
            if (dvcode == "")
                return;
            //get loai
            DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(dvcode, conpk);
            int NhomPL = 0;
            if (dtPL.Rows.Count > 0)
                NhomPL = int.Parse(dtPL.Rows[0]["IDLoai"].ToString());
            switch (NhomPL)
            {
                case 1://CL
                    SoTieuBan = TaoSoTB(hensu.FS, hensu.LengSoCatLanh);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengSoCatLanh);
                    txtLoaiBenhPham.Text = hensu.FS.ToString();
                    break;
                case 2://GPB
                    SoTieuBan = TaoSoTB(hensu.GPB, hensu.LengTeBao);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengTeBao);
                    txtLoaiBenhPham.Text = hensu.GPB.ToString();
                    break;
                case 3://FNA
                    SoTieuBan = TaoSoTB(hensu.FNA, hensu.LengTeBao);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengTeBao);
                    txtLoaiBenhPham.Text = hensu.FNA.ToString();
                    break;
                case 4://PAP
                    SoTieuBan = TaoSoTB(hensu.PAP, hensu.LengTeBao);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengTeBao);
                    txtLoaiBenhPham.Text = hensu.PAP.ToString();
                    comDVGuiMau.EditValue = "DR";
                    break;
                case 7://hmmd
                    SoTieuBan = TaoSoTB(hensu.HMMD, hensu.LengTeBao);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengTeBao);
                    txtLoaiBenhPham.Text = hensu.HMMD.ToString();
                    break;
                case 8://nhuom dat biet
                    SoTieuBan = TaoSoTB(hensu.SPG, hensu.LengTeBao);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengTeBao);
                    txtLoaiBenhPham.Text = hensu.SPG.ToString();
                    break;
            }

            txtSoTieuBan.Text = SoTieuBan;
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            CreSoTieuBan();
            btnXacNhan.Enabled = true;           
            initControl(this);
            dxErrorProvider1.ClearErrors();
        }

        private void comDichVu_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit selectedRows = (SearchLookUpEdit)sender;
            DataRowView dr = (DataRowView)selectedRows.Properties.View.GetRow(selectedRows.Properties.GetIndexByKeyValue(selectedRows.EditValue));
            if (dr != null)
            {
                lblDVCode.Text = dr.Row[0].ToString();
                lblDonGia.Text = dr.Row[2].ToString();
                lblSoTien.Text = Uit.it_Parse.ToInteger(dr.Row[2]).ToString("#,#");
                CreSoTieuBan();
            }
            else
            {
                lblDVCode.Text = "";
                lblSoTien.Text = "0";
                lblDonGia.Text = "0";
            }
            
        }
  
    }
}