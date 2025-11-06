using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.Linq;
using System.Linq;
using BUS;
using DTO;
using System.Data.SqlClient;
using DevExpress.XtraReports.UI;

namespace GPB_PKDUYKHANG
{
    public partial class frmBaoCaoThuLaoXN : DevExpress.XtraEditors.XtraForm
    {
        public frmBaoCaoThuLaoXN()
        {
            InitializeComponent();
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            int Loai = Convert.ToInt32(radLoaiBaoCao.EditValue);
            string TuNgay
                    = DateTime.Parse(dateTuNgay.EditValue.ToString()).ToString("yyyy-MM-dd");

            string DenNgay
                    = DateTime.Parse(dateDenNgay.EditValue.ToString()).ToString("yyyy-MM-dd");

            int LoaiDVu = int.Parse(comLoaiDVu.EditValue.ToString());
            dsXacNhan dsSoQLy = new dsXacNhan();
            DataTable SoCa = new DataTable();

            List<TK_ThuLaoTH> rptData = new List<TK_ThuLaoTH>();
            double TongTriGia = 0;
            
            switch (Loai)
            {
                case 5://tong hop xac nhan      
                    DataRow drAdd;
                    rptData = ThongKeBUS.BC_ThuLao_THXN(TuNgay, DenNgay, conpk);
                    if (rptData == null)
                        return;
                    foreach (var item in rptData)
                    {
                        drAdd = dsSoQLy.dtBCThuLao_TH.NewRow();
                        drAdd["DVuCode"] = item.DVuCode;
                        drAdd["TenDVu"] = item.TenDVu;
                        drAdd["DonGia"] = item.DonGia;

                        drAdd["SlgNTru"] = item.SlgNTru;
                        drAdd["SlgNgTru"] = item.SlgNgTru;
                        drAdd["SlgCTtrinh"] = item.SlgCT;
                        drAdd["SlgKSK"] = item.SlgKSK;
                        drAdd["SlgMG"] = item.SlgMG;
                        drAdd["SlgTong"] = item.SlgTongDV;
                        drAdd["slgKQ"] = item.slgKQ;

                        drAdd["TriGiaNTru"] = item.TienNTru;
                        drAdd["TriGiaNgTru"] = item.TienNgTru;
                        drAdd["TriGiaCT"] = item.TienCT;
                        drAdd["TriGiaMG"] = item.TienMG;
                        drAdd["TriGiaKSK"] = item.TienKSK;

                        dsSoQLy.dtBCThuLao_TH.Rows.Add(drAdd);
                    }

                    var tgt = rptData.Select(t => t.TienNgTru).Sum()
                            + rptData.Select(t => t.TienNTru).Sum()
                            + rptData.Select(t => t.TienCT).Sum()
                            + rptData.Select(t => t.TienMG).Sum()
                            + rptData.Select(t => t.TienKSK).Sum();

                    rptBCThuLao_TH rpt_BCThuLao_TH = new rptBCThuLao_TH();

                    DateTime date = DateTime.Parse(dateTuNgay.EditValue.ToString());
                    DateTime date2 = DateTime.Parse(dateDenNgay.EditValue.ToString());
                    if (date == date2)
                    {
                        rpt_BCThuLao_TH.txtNgayBaoCao.Text = "Ngày " + date.Day.ToString("00")
                                 + " tháng " + date.Month.ToString("00")
                                 + " năm " + date.Year;
                    }
                    else
                    {
                        rpt_BCThuLao_TH.txtNgayBaoCao.Text = "Từ ngày " + date.Day.ToString("00")
                                + "/" + date.Month.ToString("00")
                                + "/" + date.Year
                                + " đến ngày " + date2.Day.ToString("00")
                                + "/" + date2.Month.ToString("00")
                                + "/" + date2.Year;
                    }

                    rpt_BCThuLao_TH.txtNgayBC.Text = "Ngày " + DateTime.Now.Day.ToString("00")
                                 + " tháng " + DateTime.Now.Month.ToString("00")
                                 + " năm " + DateTime.Now.Year;

                    rpt_BCThuLao_TH.txtTongGiaTri.Text = Uit.it_Parse.ToDouble(TongTriGia).ToString("###,##");
                    if (UserDTO.MaDonVi == "B4")
                    {
                        rpt_BCThuLao_TH.txtNguoiKy.Text = "Người lập phiếu";
                    }
                    else
                    {
                        rpt_BCThuLao_TH.txtNguoiKy.Text = "Trưởng khoa giải phẫu bệnh";
                    }

                    rpt_BCThuLao_TH.txtTongGiaTri.Text = Uit.it_Parse.ToLong(tgt).ToString("###,##");
                    rpt_BCThuLao_TH.txtTitle.Text = "THỐNG KÊ XÁC NHẬN GIẢI PHẪU BỆNH";
                    rpt_BCThuLao_TH.lblGioIn.Text = "Giờ In: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    rpt_BCThuLao_TH.DataSource = dsSoQLy;
                    rpt_BCThuLao_TH.ShowPreview();
                    //}
                    break;
                case 2://Báo cáo chi tiet
                    SoCa = ThongKeBUS.BC_ThuLao_XN_CT(TuNgay, DenNgay, LoaiDVu, Loai, conpk);
                    if (SoCa != null)
                    {
                       
                        int DonGia = 0;
                        int thangGet = 0;
                        DateTime Thang1 = Convert.ToDateTime(TuNgay).AddMonths(1);
                        DateTime Thang2 = Convert.ToDateTime(TuNgay).AddMonths(2);
                        int thangKQ = 0;
                        thangGet = Convert.ToDateTime(TuNgay).Month;
                        for (int i = 0; i < SoCa.Rows.Count; i++)
                        {
                            drAdd = dsSoQLy.dtBCThuLao_CT.NewRow();
                            drAdd["SoHS"] = SoCa.Rows[i]["SoHS"];
                            drAdd["SoBN"] = SoCa.Rows[i]["SoBN"];
                            drAdd["SoTieuBan"] = SoCa.Rows[i]["SoTieuBan"];
                            drAdd["HoTen"] = SoCa.Rows[i]["HoTen"];
                            drAdd["NamSinh"] = SoCa.Rows[i]["NamSinh"];
                            drAdd["NgayNop"] = SoCa.Rows[i]["NgayNop"];
                            drAdd["LoaiBN"] = SoCa.Rows[i]["LoaiBN"];
                            drAdd["NgayNhan"] = SoCa.Rows[i]["NgayNhan"];
                            drAdd["SlgXN"] = SoCa.Rows[i]["Slg"];

                            if (SoCa.Rows[i]["LoaiBN"].ToString() == "1")
                            {
                                drAdd["TenLoaiBN"] = "Ngoại trú";
                            }
                            else if (SoCa.Rows[i]["LoaiBN"].ToString() == "2")
                            {
                                drAdd["TenLoaiBN"] = "Nội trú";
                            }
                            else if (SoCa.Rows[i]["LoaiBN"].ToString() == "4")
                            {
                                drAdd["TenLoaiBN"] = "Chương trình";
                            }
                            else if (SoCa.Rows[i]["LoaiBN"].ToString() == "5")
                            {
                                drAdd["TenLoaiBN"] = "Khám sức khoẻ";
                            }
                            else
                            {
                                drAdd["TenLoaiBN"] = "Miễn giảm";
                            }
                            drAdd["TenDVu"] = SoCa.Rows[i]["TenDVu"];
                            drAdd["DonGia"] = SoCa.Rows[i]["DonGia"];
                            drAdd["Slg"] = SoCa.Rows[i]["Slg"];
                            drAdd["DVuCode"] = SoCa.Rows[i]["DVuCode"];
                            int ou = 1;
                            if (int.TryParse(drAdd["Slg"].ToString(), out ou))
                            {
                                drAdd["ThanhTien"] = Convert.ToInt32(drAdd["Slg"])
                                                    * Convert.ToInt32(drAdd["DonGia"]);
                            }
                            else
                            {
                                drAdd["ThanhTien"] = drAdd["DonGia"];
                            }
                                                       
                            if (SoCa.Rows[i]["NgayKQ"].ToString() != "")
                            {
                                thangKQ = 0;
                                thangKQ = Convert.ToDateTime(SoCa.Rows[i]["NgayKQ"]).Month;
                                if (thangKQ - thangGet == 0)
                                {
                                    drAdd["NgayKQ"] = SoCa.Rows[i]["NgayKQ"];
                                    drAdd["SlgKQ"] = SoCa.Rows[i]["Slg"];
                                }
                                else if (thangKQ - thangGet == 1)//ket qua ra o thang sau
                                {
                                    drAdd["NgayKQ1"] = SoCa.Rows[i]["NgayKQ"];
                                    drAdd["SlgKQ1"] = SoCa.Rows[i]["Slg"];
                                }
                                else//tra ket qua sau 2 thang
                                {
                                    drAdd["NgayKQ2"] = SoCa.Rows[i]["NgayKQ"];
                                    drAdd["SlgKQ2"] = SoCa.Rows[i]["Slg"];
                                }                                
                                
                            }
                            dsSoQLy.dtBCThuLao_CT.Rows.Add(drAdd);
                        }

                        rptBCThuLao_XN_CT rpt_BCThuLao_XN_CT = new rptBCThuLao_XN_CT();
                        DateTime dateXN_CT = DateTime.Parse(dateTuNgay.EditValue.ToString());
                        DateTime dateXN_CT2 = DateTime.Parse(dateDenNgay.EditValue.ToString());
                        if (dateXN_CT == dateXN_CT2)
                        {
                            rpt_BCThuLao_XN_CT.txtNgayBaoCao.Text = "Ngày " + dateXN_CT.Day.ToString("00")
                                     + " tháng " + dateXN_CT.Month.ToString("00")
                                     + " năm " + dateXN_CT.Year;
                        }
                        else
                        {
                            rpt_BCThuLao_XN_CT.txtNgayBaoCao.Text = "Từ ngày " + dateXN_CT.Day.ToString("00")
                                    + "/" + dateXN_CT.Month.ToString("00")
                                    + "/" + dateXN_CT.Year
                                    + " đến ngày " + dateXN_CT2.Day.ToString("00")
                                    + "/" + dateXN_CT2.Month.ToString("00")
                                    + "/" + dateXN_CT2.Year;
                        }
                        //rpt.txtTitle.Text = "THỐNG KÊ CHI TIẾT KẾT QUẢ DỊCH VỤ GIẢI PHẪU BỆNH";
                        if (int.Parse(comLoaiDVu.EditValue.ToString()) == 9)
                        {
                            rpt_BCThuLao_XN_CT.txtTenDV.Text = "KHOA GIẢI PHẨU BỆNH";
                        }
                        else
                        {
                            rpt_BCThuLao_XN_CT.txtTenDV.Text = comLoaiDVu.Text.ToUpper();
                        }
                        if (UserDTO.MaDonVi == "B4")
                        {
                            rpt_BCThuLao_XN_CT.txtNguoiKy.Text = "Người lập phiếu";
                        }
                        else
                        {
                            rpt_BCThuLao_XN_CT.txtNguoiKy.Text = "Trưởng khoa giải phẫu bệnh";
                        }
                       
                        rpt_BCThuLao_XN_CT.txtNgayKQ.Text = "Ngày có KQ tháng " + thangGet.ToString();
                       
                        rpt_BCThuLao_XN_CT.txtNgayKQ1.Text = "Ngày có KQ tháng " + Thang1.Month.ToString();
                        rpt_BCThuLao_XN_CT.txtNgayKQ2.Text = "Ngày có KQ tháng " + Thang2.Month.ToString();

                        if (Thang1.Year > Convert.ToDateTime(TuNgay).Year)
                        {
                            rpt_BCThuLao_XN_CT.txtNgayKQ1.Text += "/" + (DateTime.Today.Year + 1).ToString("##");                           
                        }
                        if (Thang2.Year > Convert.ToDateTime(TuNgay).Year)
                        {                           
                            rpt_BCThuLao_XN_CT.txtNgayKQ2.Text += "/" + (DateTime.Today.Year + 1).ToString("##");
                        }
                        rpt_BCThuLao_XN_CT.lblGioIn.Text = "Giờ In: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        rpt_BCThuLao_XN_CT.DataSource = dsSoQLy;
                        rpt_BCThuLao_XN_CT.ShowPreview();
                    }
                    break;
                case 3://Báo cáo
                    SoCa = ThongKeBUS.BC_ThuLao_XN_CT(TuNgay, DenNgay, LoaiDVu, Loai, conpk);
                    SoCa.DefaultView.Sort = "NgayNhan, NgayKQ";
                    if (SoCa != null)
                    {
                        DataRow drAdd_XN_CT;
                        int DonGia = 0;
                        int thangGet = 0;
                        DateTime Thang1 = Convert.ToDateTime(TuNgay).AddMonths(1);
                        DateTime Thang2 = Convert.ToDateTime(TuNgay).AddMonths(2);
                        int thangKQ = 0;
                        thangGet = Convert.ToDateTime(TuNgay).DayOfYear;
                        string KetLuan="", DaiThe="", ViThe="";
                        for (int i = 0; i < SoCa.Rows.Count; i++)
                        {
                            drAdd_XN_CT = dsSoQLy.dtBCThuLao_CT.NewRow();
                            drAdd_XN_CT["SoHS"] = SoCa.Rows[i]["SoHS"];
                            drAdd_XN_CT["SoBN"] = SoCa.Rows[i]["SoBN"];
                            drAdd_XN_CT["SoTieuBan"] = SoCa.Rows[i]["SoTieuBan"];
                            drAdd_XN_CT["HoTen"] = SoCa.Rows[i]["HoTen"];
                            drAdd_XN_CT["NamSinh"] = SoCa.Rows[i]["NamSinh"];
                            drAdd_XN_CT["NgayNop"] = SoCa.Rows[i]["NgayNop"];
                            drAdd_XN_CT["LoaiBN"] = SoCa.Rows[i]["LoaiBN"];
                            drAdd_XN_CT["NgayNhan"] = SoCa.Rows[i]["NgayNhan"];
                            drAdd_XN_CT["SlgXN"] = SoCa.Rows[i]["Slg"];
                            KetLuan = Uit.it_Font.VNIToUnicode(SoCa.Rows[i]["KetLuan"]);
                            DaiThe  = Uit.it_Font.VNIToUnicode(SoCa.Rows[i]["KQDaiThe"]);
                            ViThe   = Uit.it_Font.VNIToUnicode(SoCa.Rows[i]["KQViThe"]).Trim();
                            if(DaiThe == "NNull")
                                DaiThe = "";
                            if (ViThe == "NNull")
                                ViThe = "";
                            if(KetLuan == "NNull" )
                                 KetLuan = "";
                            drAdd_XN_CT["BacSi"] = SoCa.Rows[i]["BacSi"];
                            drAdd_XN_CT["KetLuan"] = "[Đại Thể]: " + DaiThe + "\n\r"
                                               + "[Kết Luận]: " + KetLuan;
                         
                            if (SoCa.Rows[i]["LoaiBN"].ToString() == "1")
                            {
                                drAdd_XN_CT["TenLoaiBN"] = "Ngoại trú";
                            }
                            else if (SoCa.Rows[i]["LoaiBN"].ToString() == "2")
                            {
                                drAdd_XN_CT["TenLoaiBN"] = "Nội trú";
                            }
                            else if (SoCa.Rows[i]["LoaiBN"].ToString() == "4")
                            {
                                drAdd_XN_CT["TenLoaiBN"] = "Chương trình";
                            }
                            else if (SoCa.Rows[i]["LoaiBN"].ToString() == "5")
                            {
                                drAdd_XN_CT["TenLoaiBN"] = "Khám sức khoẻ";
                            }
                            else
                            {
                                drAdd_XN_CT["TenLoaiBN"] = "Miễn giảm";
                            }
                            drAdd_XN_CT["TenDVu"] = SoCa.Rows[i]["TenDVu"];
                            drAdd_XN_CT["DonGia"] = SoCa.Rows[i]["DonGia"];
                            int ou = 1;                          

                            if (SoCa.Rows[i]["NgayKQ"].ToString() != "")
                            {
                                thangKQ = 0;
                                thangKQ = Convert.ToDateTime(SoCa.Rows[i]["NgayKQ"]).DayOfYear;
                                int dist = thangKQ - thangGet;
                                if (dist <=3 )
                                {
                                    drAdd_XN_CT["NgayKQ"] = SoCa.Rows[i]["NgayKQ"];
                                    drAdd_XN_CT["SlgKQ"] = SoCa.Rows[i]["Slg"];
                                }
                                else if (dist > 3)//ket qua ra o thang sau
                                {
                                    drAdd_XN_CT["NgayKQ1"] = SoCa.Rows[i]["NgayKQ"];
                                    drAdd_XN_CT["SlgKQ1"] = SoCa.Rows[i]["Slg"];
                                }
                            }

                            if (ViThe == "" && drAdd_XN_CT["NgayKQ"].ToString() !="")
                            {
                                drAdd_XN_CT["KQDaiThe"] = "";
                                drAdd_XN_CT["KQViThe"] = "";
                                drAdd_XN_CT["NgayKQ"] = "";
                                drAdd_XN_CT["SlgKQ"] = 0;
                                drAdd_XN_CT["NgayKQ1"] = "";
                                drAdd_XN_CT["SlgKQ1"] = 0;
                            }
                            string TTKySo = "";
                            if (Uit.it_Parse.ToInteger( SoCa.Rows[i]["isKySo"]) == 1)
                            {
                                TTKySo = "Đã Kỹ Ngày:" + SoCa.Rows[i]["NgayKy"].ToString() + " -- ";
                            }
                            else
                            {
                                TTKySo = "";
                            }
                            drAdd_XN_CT["GhiChu"] = TTKySo  + Uit.it_Font.VNIToUnicode(SoCa.Rows[i]["GhiChu"]);
                            dsSoQLy.dtBCThuLao_CT.Rows.Add(drAdd_XN_CT);
                        }

                        rptBCTT_XN_CT rpt = new rptBCTT_XN_CT();
                        DateTime date_XN_CT = DateTime.Parse(dateTuNgay.EditValue.ToString());
                        DateTime date_XN_CT2 = DateTime.Parse(dateDenNgay.EditValue.ToString());
                        if (date_XN_CT == date_XN_CT2)
                        {
                            rpt.txtNgayBaoCao.Text = "Ngày " + date_XN_CT.Day.ToString("00")
                                     + " tháng " + date_XN_CT.Month.ToString("00")
                                     + " năm " + date_XN_CT.Year;
                        }
                        else
                        {
                            rpt.txtNgayBaoCao.Text = "Từ ngày " + date_XN_CT.Day.ToString("00")
                                    + "/" + date_XN_CT.Month.ToString("00")
                                    + "/" + date_XN_CT.Year
                                    + " đến ngày " + date_XN_CT2.Day.ToString("00")
                                    + "/" + date_XN_CT2.Month.ToString("00")
                                    + "/" + date_XN_CT2.Year;
                        }
                        //rpt.txtTitle.Text = "THỐNG KÊ CHI TIẾT KẾT QUẢ DỊCH VỤ GIẢI PHẪU BỆNH";
                        if (int.Parse(comLoaiDVu.EditValue.ToString()) == 9)
                        {
                            rpt.txtTenDV.Text = "KHOA GIẢI PHẨU BỆNH";
                        }
                        else
                        {
                            rpt.txtTenDV.Text = comLoaiDVu.Text.ToUpper();
                        }
                        if (UserDTO.MaDonVi == "B4")
                        {
                            rpt.txtNguoiKy.Text = "Người lập phiếu";
                        }
                        else
                        {
                            rpt.txtNguoiKy.Text = "Trưởng khoa giải phẫu bệnh";
                        }
                     
                        rpt.lblGioIn.Text = "Giờ In: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        dsSoQLy.dtBCThuLao_CT.DefaultView.Sort = "SoTieuBan";
                        rpt.DataSource = dsSoQLy;
                        rpt.ShowPreview();
                    }
                    break; 
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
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

        SqlConnection conpk;
        public void CnPKham()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = new SqlConnection();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        private void frmBaoCaoThuLao_GPB_Load(object sender, EventArgs e)
        {
            CnPKham();

            dateTuNgay.DateTime = DateTime.Now.Date;
            dateDenNgay.DateTime = DateTime.Now.Date;
            radLoaiBaoCao.EditValue = 5;

            DataTable dtLoaiDVu = new DataTable();
            dtLoaiDVu.Columns.Add("IDLoai", typeof(int));
            dtLoaiDVu.Columns.Add("TenLoai", typeof(string));

            DataRow dr = dtLoaiDVu.NewRow();
             dr["IDLoai"] = hensu.FS;
             dr["TenLoai"] = "Cắt lạnh";
             dtLoaiDVu.Rows.Add(dr);

             dr = dtLoaiDVu.NewRow();
             dr["IDLoai"] = hensu.GPB;
             dr["TenLoai"] = "Giải phẫu bệnh";
             dtLoaiDVu.Rows.Add(dr);

            dr = dtLoaiDVu.NewRow();
            dr["IDLoai"] = hensu.HMMD;
            dr["TenLoai"] = "Hóa mô miễn dịch";
            dtLoaiDVu.Rows.Add(dr);

            dr = dtLoaiDVu.NewRow();
             dr["IDLoai"] = hensu.PAP;
             dr["TenLoai"] = "PAP";
             dtLoaiDVu.Rows.Add(dr);

             dr = dtLoaiDVu.NewRow();
             dr["IDLoai"] = hensu.FNA;
             dr["TenLoai"] = "FNA";
             dtLoaiDVu.Rows.Add(dr);

             dr = dtLoaiDVu.NewRow();
             dr["IDLoai"] = 9;
             dr["TenLoai"] = "Tất cả";
             dtLoaiDVu.Rows.Add(dr);

            comLoaiDVu.Properties.DataSource = dtLoaiDVu;

            comLoaiDVu.EditValue = 9;
        }

        private void radLoaiBaoCao_EditValueChanged(object sender, EventArgs e)
        {
            
        }

        private void comLoaiDVu_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}