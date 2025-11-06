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
    public partial class frmBaoCaoThuLao_GPB : DevExpress.XtraEditors.XtraForm
    {
        public frmBaoCaoThuLao_GPB()
        {
            InitializeComponent();
        }
		
        private DataTable JoinDataTables(DataTable t1, DataTable t2, params Func<DataRow, DataRow, bool>[] joinOn)
        {
            DataTable result = new DataTable();
            foreach (DataColumn col in t1.Columns)
            {
                if (result.Columns[col.ColumnName] == null)
                    result.Columns.Add(col.ColumnName, col.DataType);
            }
            foreach (DataColumn col in t2.Columns)
            {
                if (result.Columns[col.ColumnName] == null)
                    result.Columns.Add(col.ColumnName, col.DataType);
            }
            foreach (DataRow row1 in t1.Rows)
            {
                var joinRows = t2.AsEnumerable().Where(row2 =>
                {
                    foreach (var parameter in joinOn)
                    {
                        if (!parameter(row1, row2)) return false;
                    }
                    return true;
                });
                foreach (DataRow fromRow in joinRows)
                {
                    DataRow insertRow = result.NewRow();
                    foreach (DataColumn col1 in t1.Columns)
                    {
                        insertRow[col1.ColumnName] = row1[col1.ColumnName];
                    }
                    foreach (DataColumn col2 in t2.Columns)
                    {
                        insertRow[col2.ColumnName] = fromRow[col2.ColumnName];
                    }
                    result.Rows.Add(insertRow);
                }
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
            DataRow drAdd;            
          
            switch ( Loai )
            {
                case 1://tong hop ket qua
                    rptData = ThongKeBUS.BC_ThuLao_TH(TuNgay, DenNgay, LoaiDVu, conpk);
                    if (rptData == null)
                        return;
                   
                    foreach (var item in rptData)
                    {
                        drAdd = dsSoQLy.dtBCThuLao_TH.NewRow();
                        drAdd["DVuCode"] = item.DVuCode;
                        drAdd["TenDVu"] = item.TenDVu;
                        drAdd["DonGia"] = item.SoTien;
                       

                        drAdd["SlgNTru"] = item.SlgNTru;
                        drAdd["SlgNgTru"] = item.SlgNgTru;
                        drAdd["SlgCTtrinh"] = item.SlgCT;
                        drAdd["SlgKSK"] = item.SlgKSK;
                        drAdd["SlgMG"] = item.SlgMG;
                        drAdd["SlgTong"] = item.SlgTongDV;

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
                    DateTime date1 = DateTime.Parse(dateTuNgay.EditValue.ToString());
                    DateTime date21 = DateTime.Parse(dateDenNgay.EditValue.ToString());
                 
                    if (date1 == date21)
                    {
                        rpt_BCThuLao_TH.txtNgayBaoCao.Text = "Ngày " + date1.Day.ToString("00")
                                 + " tháng " + date1.Month.ToString("00")
                                 + " năm " + date1.Year;
                    }
                    else
                    {
                        rpt_BCThuLao_TH.txtNgayBaoCao.Text = "Từ ngày " + date1.Day.ToString("00")
                                + "/" + date1.Month.ToString("00")
                                + "/" + date1.Year
                                + " đến ngày " + date21.Day.ToString("00")
                                + "/" + date21.Month.ToString("00")
                                + "/" + date21.Year;
                    }

                    rpt_BCThuLao_TH.txtNgayBC.Text = "Ngày " + DateTime.Now.Day.ToString("00")
                                 + " tháng " + DateTime.Now.Month.ToString("00")
                                 + " năm " + DateTime.Now.Year;

                    rpt_BCThuLao_TH.txtTongGiaTri1.Text = TongTriGia.ToString("###,##");
                    if (Loai == 1)
                    {
                        rpt_BCThuLao_TH.txtTitle.Text = "THỐNG KÊ TỔNG HỢP KẾT QUẢ THỰC HIỆN GIẢI PHẪU BỆNH";
                    }
                    else
                    {
                        rpt_BCThuLao_TH.txtTitle.Text = "THỐNG XÁC NHẬN GIẢI PHẪU BỆNH";
                    }

                    if (UserDTO.MaDonVi == "B4")
                    {
                        rpt_BCThuLao_TH.txtNguoiKy.Text = "Người lập phiếu";
                    }
                    else
                    {
                        rpt_BCThuLao_TH.txtNguoiKy.Text = "Trưởng khoa giải phẫu bệnh";
                    }

                    rpt_BCThuLao_TH.txtTongGiaTri1.Text = Uit.it_Parse.ToDouble(tgt).ToString("###,##");
                    rpt_BCThuLao_TH.lblGioIn.Text = "Giờ In: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    rpt_BCThuLao_TH.DataSource = dsSoQLy;
                                       
                    rpt_BCThuLao_TH.ShowPreview();
                    
                    break;
                case 4://chi tiet theo kq      
                    SoCa = ThongKeBUS.BC_ThuLao_KQ_CT(TuNgay, DenNgay, LoaiDVu, Loai, conpk);
                    
                    if (SoCa != null)
                    {                      
                        
                        for (int i = 0; i < SoCa.Rows.Count; i++)
                        {
                            drAdd = dsSoQLy.dtBCThuLao_CT.NewRow();
                            drAdd["SoHS"]       = SoCa.Rows[i]["SoHS"];
                            drAdd["SoBN"]       = SoCa.Rows[i]["SoBN"];
                            drAdd["SoTieuBan"]  = SoCa.Rows[i]["SoTieuBan"];
                            drAdd["HoTen"]      = SoCa.Rows[i]["HoTen"];
                            drAdd["NamSinh"]    = SoCa.Rows[i]["NamSinh"];
                            drAdd["NgayNop"]    = SoCa.Rows[i]["NgayNop"];
                            drAdd["LoaiBN"]     = SoCa.Rows[i]["LoaiBN"];
                            drAdd["NgayNhan"]   = SoCa.Rows[i]["NgayNhan"];
                            drAdd["NgayKQ"]     = SoCa.Rows[i]["NgayKQ"];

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

                            if (SoCa.Rows[i]["NgayKQ"].ToString() == "")
                            {
                                drAdd["SlgXN"] = SoCa.Rows[i]["Slg"];
                            }
                            else
                            {
                                drAdd["SlgXN"] = SoCa.Rows[i]["Slg"];
                                drAdd["SlgKQ"] = SoCa.Rows[i]["Slg"];
                            }
                            dsSoQLy.dtBCThuLao_CT.Rows.Add(drAdd);
                        }

                        rptBCThuLao_KQ_CT rptThuLao_KQ_CT = new rptBCThuLao_KQ_CT();
                        DateTime date4 = DateTime.Parse(dateTuNgay.EditValue.ToString());
                        DateTime date24 = DateTime.Parse(dateDenNgay.EditValue.ToString());
                        if (date4 == date24)
                        {
                            rptThuLao_KQ_CT.txtNgayBaoCao.Text = "Ngày " + date4.Day.ToString("00")
                                     + " tháng " + date4.Month.ToString("00")
                                     + " năm " + date4.Year;
                        }
                        else
                        {
                            rptThuLao_KQ_CT.txtNgayBaoCao.Text = "Từ ngày " + date4.Day.ToString("00")
                                    + "/" + date4.Month.ToString("00")
                                    + "/" + date4.Year
                                    + " đến ngày " + date24.Day.ToString("00")
                                    + "/" + date24.Month.ToString("00")
                                    + "/" + date24.Year;
                        }
                        if (UserDTO.MaDonVi == "B4")
                        {
                            rptThuLao_KQ_CT.txtNguoiKy.Text = "Người lập phiếu";
                        }
                        else
                        {
                            rptThuLao_KQ_CT.txtNguoiKy.Text = "Phụ trách khoa giải phẫu bệnh";
                        }
                        rptThuLao_KQ_CT.lblGioIn.Text = "Giờ In: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        rptThuLao_KQ_CT.DataSource = dsSoQLy;
                        rptThuLao_KQ_CT.ShowPreview();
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
            radLoaiBaoCao.EditValue = 1;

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

    }
}