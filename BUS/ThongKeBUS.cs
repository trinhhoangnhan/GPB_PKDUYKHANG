using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Linq;
using System.Linq;
using DAO;
using DTO;
using System.Data.SqlClient;
namespace BUS
{
    public static class ThongKeBUS
    {
        public static DataTable ThongKeDaXN(string tungay, string denngay,string dviGui)
        {            
            DataTable dtKQ = new DataTable();
            if(dviGui =="")
                dtKQ = ThongKeDAO.ThongKeDaXN(tungay, denngay);
            else  
                dtKQ = ThongKeDAO.ThongKeDaXN(tungay, denngay, dviGui);
            if (dtKQ != null)
            {
                string dvCode="";
                string[] arrTen;
                string Ho="";
                int tongTB = 0, tongGPB =0;
                for (int i = 0; i < dtKQ.Rows.Count; i++)
                {                    
                    if (dtKQ.Rows[i]["idmau"].ToString() == "2")
                    {
                        tongGPB += 1;
                        dtKQ.Rows[i]["mau"] = "GPB";
                    }
                    else
                    {
                        tongTB += 1;
                        dtKQ.Rows[i]["mau"] = "TB";
                    }

                    if (dtKQ.Rows[i]["ksk"].ToString()=="1")
                    {
                        dtKQ.Rows[i]["donvicd"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["donvicd"]);
                    }
                    dtKQ.Rows[i]["tongTB"] = tongTB;
                    dtKQ.Rows[i]["tongGPB"] = tongGPB;

                    arrTen = dtKQ.Rows[i]["HoTen"].ToString().Split(' ');
                    dtKQ.Rows[i]["Ten"] = arrTen[arrTen.Length - 1];
                    Ho = "";
                    for (int k = 0; k < arrTen.Length - 1; k++)
                    {
                        Ho += arrTen[k].ToString()+" ";
                    }
                    dtKQ.Rows[i]["HoTen"] = Ho;
                }
            }
            // sort table
            DataView dv = dtKQ.DefaultView;
            dv.Sort = "SoTieuBan ASC";
            DataTable data = new DataTable();
            data = dv.ToTable();
            int stt = 0;
            //danh so tt
            for (int i = 0; i < data.Rows.Count; i++)
            {
                stt += 1;
                data.Rows[i]["stt"] = stt;
            }
            return  data;
        }

        public static DataTable TimKetQua(string tungay, string denngay)
        {
            DataTable dtKQ = new DataTable();
            dtKQ = ThongKeDAO.TimKetQua(tungay, denngay);
            if (dtKQ != null)
            {
                for (int i = 0; i < dtKQ.Rows.Count; i++)
                {
                    if ((Boolean)dtKQ.Rows[i]["GioiTinh"])
                    {
                        dtKQ.Rows[i]["gioi"] = "Nam";
                    }
                    else
                    {
                        dtKQ.Rows[i]["gioi"] = "Nữ";
                    }
                    
                    int namsinh = Convert.ToInt32(dtKQ.Rows[i]["NamSinh"]);
                    dtKQ.Rows[i]["tuoi"] = DateTime.Today.Year - namsinh;
                    dtKQ.Rows[i]["nam"] = 
                        namsinh.ToString() + " (" + dtKQ.Rows[i]["tuoi"].ToString() + ")";

                    dtKQ.Rows[i]["KQDaiThe"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["KQDaiThe"]);
                    if (dtKQ.Rows[i]["KQDaiThe"].ToString() == "NNull")
                        dtKQ.Rows[i]["KQDaiThe"] = "";
                    dtKQ.Rows[i]["KQViThe"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["KQViThe"]);
                    
                    if (dtKQ.Rows[i]["KQViThe"].ToString() == "NNull")
                        dtKQ.Rows[i]["KQViThe"] = "";
                    dtKQ.Rows[i]["KetLuan"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["KetLuan"]);
                    
                    if (dtKQ.Rows[i]["KetLuan"].ToString() == "NNull")
                        dtKQ.Rows[i]["KetLuan"] = "";
                    dtKQ.Rows[i]["tendvu"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["tendvu"]);
                }
            }
            return dtKQ;
        }

        public static DataTable BC_ThuLaoCatLanh_KTV(string tungay, string denngay)
        {
            return ThongKeDAO.BC_ThuLaoCatLanh_KTV(tungay, denngay);
        }

        public static DataTable BC_ThuLaoCatLanh_BS(string tungay, string denngay)
        {
            return ThongKeDAO.BC_ThuLaoCatLanh_BS(tungay, denngay);
        }
        public static DataTable BC_ThuLao_TH_Dt(string tungay, string denngay
                                            , int LoaiDVu)
        {
            DataTable dtRs =null;
            dtRs = ThongKeDAO.BC_ThuLao_TH_ByDoan(tungay, denngay, LoaiDVu);
            
            List<TK_ThuLaoTH> target;
            target = dtRs.AsEnumerable()
            .Select(row => new TK_ThuLaoTH
            {
                // assuming column 0's type is Nullable<long>
                DVuCode = String.IsNullOrEmpty(row.Field<string>("DVuCode"))
                                    ? " " : row.Field<string>("DVuCode"),
                SoTieuBan = String.IsNullOrEmpty(row.Field<string>("SoTieuBan"))
                                    ? " " : row.Field<string>("SoTieuBan"),
                SoTien = Uit.it_Parse.ToDouble(row.Field<int>("DonGia")) *
                        Uit.it_Parse.ToInteger(row.Field<int>("Slg")),
                LoaiBN = Uit.it_Parse.ToInteger(row.Field<Int32>("LoaiBN")),
                LoaiKQ = Uit.it_Parse.ToInteger(row.Field<Int32>("LoaiKQ")),
                SoNhapVien = String.IsNullOrEmpty(row.Field<string>("SoNhapVien"))
                                   ? " " : row.Field<string>("SoNhapVien"),
                SoBN = String.IsNullOrEmpty(row.Field<string>("SoBN"))
                                   ? " " : row.Field<string>("SoBN"),
                TenDVu = String.IsNullOrEmpty(row.Field<string>("TenDVu"))
                                   ? " " : row.Field<string>("TenDVu"),
                Slg = Uit.it_Parse.ToInteger(row.Field<int>("Slg")),
                DonGia = Uit.it_Parse.ToInteger(row.Field<int>("DonGia")),
                DVChiDinh = Uit.it_Parse.ToString(row.Field<string>("DViChiDinh"))

            }).ToList();

            var rptDataw = (from item in target
                            group item by new
                            {
                                _DVuCode = item.DVuCode,
                                _DonGia = item.DonGia,
                                _DVChiDinh = item.DVChiDinh,
                                _TenDVu = item.TenDVu
                            } into grd
                            select new
                            {
                                grd.Key._DVuCode,
                                grd.Key._DonGia,
                                grd.Key._DVChiDinh,
                                grd.Key._TenDVu,
                                                               
                                lgCT = grd.Where(x => x.LoaiBN == 4).Sum(s => s.Slg),
                                TienCT = grd.Where(x => x.LoaiBN == 4).Sum(s => s.DonGia)

                            }
                       ).ToList();
            var rptdata2 = (from item in rptDataw
                            group item by new
                            {
                                _DVuCode = item._DVuCode,
                                _DonGia = item._DonGia,
                                _DVChiDinh = item._DVChiDinh,
                                _TenDV = item._TenDVu
                            } into grd
                            select new
                            {
                                grd.Key._DVuCode,
                                grd.Key._DonGia,
                                grd.Key._DVChiDinh,
                                grd.Key._TenDV,

                                SlgCT = grd.Sum(item => item.lgCT), 
                                TienCT = grd.Sum(item => item.TienCT)                           

                            }) .ToList();
            DataTable result = new DataTable("NameGroups");
            result.Columns.Add("DVuCode", typeof(string));
            result.Columns.Add("TenDVu", typeof(string));
            result.Columns.Add("Slg", typeof(string));
            result.Columns.Add("DonGia", typeof(string));           
            result.Columns.Add("DViChiDinh", typeof(string));           

            foreach (var item in rptdata2)
            {
                result.Rows.Add(item._DVuCode, item._TenDV, item.SlgCT, item._DonGia, item._DVChiDinh);
            }
            return result;
        }
        public static List<TK_ThuLaoTH> BC_ThuLao_TH(string tungay, string denngay
                                            , int LoaiDVu, SqlConnection conn)
        {
            DataTable dtRs = new DataTable();
            dtRs = ThongKeDAO.BC_ThuLao_TH(tungay, denngay, LoaiDVu, conn);
            if (dtRs == null)
                return null;           

            List<TK_ThuLaoTH> target;
            target = dtRs.AsEnumerable()
            .Select(row => new TK_ThuLaoTH
            {
                // assuming column 0's type is Nullable<long>
                DVuCode = String.IsNullOrEmpty(row.Field<string>("DVuCode"))
                                    ? " " : row.Field<string>("DVuCode"),
                SoTieuBan = String.IsNullOrEmpty(row.Field<string>("SoTieuBan"))
                                    ? " " : row.Field<string>("SoTieuBan"),
                SoTien = Uit.it_Parse.ToDouble(row.Field<int>("DonGia"))*
                        Uit.it_Parse.ToInteger(row.Field<int>("Slg")),
                LoaiBN = Uit.it_Parse.ToInteger(row.Field<Int32>("LoaiBN")),
                LoaiKQ = Uit.it_Parse.ToInteger(row.Field<Int32>("LoaiKQ")),
                SoNhapVien = String.IsNullOrEmpty(row.Field<string>("SoNhapVien"))
                                   ? " " : row.Field<string>("SoNhapVien"),
                SoBN = String.IsNullOrEmpty(row.Field<string>("SoBN"))
                                   ? " " : row.Field<string>("SoBN"),
                TenDVu = String.IsNullOrEmpty(row.Field<string>("TenDVu"))
                                   ? " " : row.Field<string>("TenDVu"),
                Slg = Uit.it_Parse.ToInteger(row.Field<int>("Slg")),
                DonGia = Uit.it_Parse.ToInteger(row.Field<int>("DonGia"))
            }).ToList();
                  
            if (LoaiDVu != 9)
            {
                target = (from item in target
                                 where item.LoaiKQ == LoaiDVu
                                select item
                              ).ToList();
            }
            var rptDataw = (from item in target
                       group item by new { _DVuCode = item.DVuCode
                                           ,_SoTien = item.DonGia 
                                           ,_LoaiBN = item.LoaiBN
                                           ,_TenDVu = item.TenDVu
                       } into grd                     
                       select new
                       {
                           grd.Key._DVuCode,
                           grd.Key._SoTien,
                           grd.Key._LoaiBN,
                           grd.Key._TenDVu,
                          
                           lgNT = grd.Where(x => x.LoaiBN == 2).Sum(s => s.Slg),
                           TienNT = grd.Where(x => x.LoaiBN == 2).Sum(s => s.SoTien) ,

                           lgNgT = grd.Where(x => x.LoaiBN == 1).Sum(s => s.Slg),
                           TienNgT = grd.Where(x => x.LoaiBN == 1).Sum(s=>s.SoTien),

                           lgCT = grd.Where(x => x.LoaiBN == 4).Sum(s => s.Slg),
                           TienCT = grd.Where(x => x.LoaiBN == 4).Sum(s=>s.SoTien),

                           lgMG = grd.Where(x => x.LoaiBN == 3).Sum(s => s.Slg),
                           TienMG = grd.Where(x => x.LoaiBN == 3).Sum(s=>s.SoTien),

                           lgKSK = grd.Where(x => x.LoaiBN == 5).Sum(s => s.Slg),
                           TienKSK = grd.Where(x => x.LoaiBN == 5).Sum(s=>s.SoTien),
                       }
                       ).ToList();
           
            var rptdata2 = (from item in rptDataw
                            group item by new { _DVuCode = item._DVuCode
                                                ,_SoTien = item._SoTien 
                                                ,_TenDV = item._TenDVu} into grd
                            select new
                            {
                                grd.Key._DVuCode,
                                grd.Key._SoTien,
                                grd.Key._TenDV,
                               
                                lgNT    = grd.Sum(item => item.lgNT),
                                lgNgT   = grd.Sum(item => item.lgNgT),
                                lgCT    = grd.Sum(item => item.lgCT),
                                lgMG    = grd.Sum(item => item.lgMG),
                                lgKSK   = grd.Sum(item => item.lgKSK),

                                TienNT  = grd.Sum(item => item.TienNT),
                                TienNgT = grd.Sum(item => item.TienNgT),
                                TienCT  = grd.Sum(item => item.TienCT),
                                TienMG  = grd.Sum(item => item.TienMG),
                                TienKSK = grd.Sum(item => item.TienKSK),

                            }).ToList();

            List<TK_ThuLaoTH> rptData = new List<TK_ThuLaoTH>();
            foreach (var item in rptdata2)
            {
                rptData.Add(new TK_ThuLaoTH {DVuCode = item._DVuCode,
                                            TenDVu = item._TenDV,
                                            SoTien = item._SoTien,                                           
                                            SlgNgTru = item.lgNgT,
                                            SlgNTru = item.lgNT,
                                            SlgCT = item.lgCT,
                                            SlgKSK = item.lgKSK,
                                            SlgMG = item.lgMG,
                                            SlgTongDV = item.lgNgT
                                                        + item.lgNT
                                                        + item.lgCT
                                                        + item.lgKSK
                                                        + item.lgMG,

                                            TienNgTru = item.TienNgT,                                          
                                            TienNTru = item.TienNT,
                                            TienCT = item.TienCT,
                                            TienKSK = item.TienKSK,
                                            TienMG = item.TienMG
                });
            }        
            return rptData;
        }
         
        public static DataTable BC_ThuLao_Liqui_TH(string tungay, string denngay)
        {
            DataTable dtRs = new DataTable();
            dtRs = ThongKeDAO.BC_ThuLao_Liqui_TH(tungay, denngay);
            if (dtRs == null)
            {
                return dtRs;
            }
            for (int i = 0; i < dtRs.Rows.Count; i++)
            {
                if (dtRs.Rows[i]["SlgNTru"].ToString() == "")
                    dtRs.Rows[i]["SlgNTru"] = 0;

                if (dtRs.Rows[i]["SlgNgTru"].ToString() == "")
                    dtRs.Rows[i]["SlgNgTru"] = 0;

                if (dtRs.Rows[i]["SlgCTtrinh"].ToString() == "")
                    dtRs.Rows[i]["SlgCTtrinh"] = 0;

                if (dtRs.Rows[i]["SlgKSK"].ToString() == "")
                    dtRs.Rows[i]["SlgKSK"] = 0;

                if (dtRs.Rows[i]["SlgMG"].ToString() == "")
                    dtRs.Rows[i]["SlgMG"] = 0;

                dtRs.Rows[i]["SlgTong"] = Convert.ToInt32(dtRs.Rows[i]["SlgNTru"])
                                          + Convert.ToInt32(dtRs.Rows[i]["SlgNgTru"])
                                          + Convert.ToInt32(dtRs.Rows[i]["SlgCTtrinh"])
                                          + Convert.ToInt32(dtRs.Rows[i]["SlgKSK"])
                                          + Convert.ToInt32(dtRs.Rows[i]["SlgMG"]);

            }

            dtRs.DefaultView.Sort = "SlgTong desc";
            dtRs = dtRs.DefaultView.ToTable();
            for (int i = 0; i < dtRs.Rows.Count; i++)
            {
                if (Convert.ToInt32(dtRs.Rows[i]["SlgTong"]) == 0)
                {
                    dtRs.Rows.RemoveAt(i);
                    i--;
                }
            }
            return dtRs;
        }

        public static List<TK_ThuLaoTH> BC_ThuLao_THXN(string tungay, string denngay, SqlConnection Conn)
        {
            DataTable dtRs = new DataTable();
            dtRs = ThongKeDAO.BC_ThuLao_THXN(tungay, denngay, Conn);
            
            if (dtRs == null)
                return null;
            List<TK_ThuLaoTH> target;
            target = dtRs.AsEnumerable()
            .Select(row => new TK_ThuLaoTH
            {
                DVuCode = String.IsNullOrEmpty(row.Field<string>("DVuCode"))
                                    ? " " : row.Field<string>("DVuCode"),

                SoTieuBan = String.IsNullOrEmpty(row.Field<string>("SoTieuBan"))
                                    ? " " : row.Field<string>("SoTieuBan"),

                SoTien = Uit.it_Parse.ToInteger(row.Field<int>("SoTien")),

                DonGia = Uit.it_Parse.ToInteger(row.Field<int>("DonGia")),

                LoaiBN = Uit.it_Parse.ToInteger(row.Field<int>("LoaiBN")),

                SoNhapVien = String.IsNullOrEmpty(row.Field<string>("SoNhapVien"))
                                   ? " " : row.Field<string>("SoNhapVien"),

                SoBN = String.IsNullOrEmpty(row.Field<string>("SoBN"))
                                   ? " " : row.Field<string>("SoBN"),

                TenDVu = String.IsNullOrEmpty(row.Field<string>("TenDVu"))
                                   ? " " : row.Field<string>("TenDVu"),

                Slg = Uit.it_Parse.ToInteger(row.Field<int>("Slg")),

                bKetQua = Uit.it_Parse.ToInteger(row.Field<int>("bKetQua1"))
                //String.IsNullOrEmpty(row.Field<string>("bKetQua1"))
                //                   ? " " : row.Field<string>("bKetQua1")
            }).ToList();

            var rptDataw = (from item in target
                            group item by new
                            {
                                _DVuCode = item.DVuCode,
                                _DonGia = item.DonGia,
                                _LoaiBN = item.LoaiBN,
                                _TenDVu = item.TenDVu
                            } into grd
                            select new
                            {
                                grd.Key._DVuCode,
                                grd.Key._DonGia,
                                grd.Key._LoaiBN,
                                grd.Key._TenDVu,
                                
                                lgNT = grd.Where(x => x.LoaiBN == 2).Sum(s => s.Slg),
                                TienNT = grd.Where(x => x.LoaiBN == 2).Sum(s => s.SoTien),

                                lgNgT = grd.Where(x => x.LoaiBN == 1).Sum(s => s.Slg),
                                TienNgT = grd.Where(x => x.LoaiBN == 1).Sum(s => s.SoTien),

                                lgCT = grd.Where(x => x.LoaiBN == 4).Sum(s => s.Slg),
                                TienCT = grd.Where(x => x.LoaiBN == 4).Sum(s => s.SoTien),

                                lgMG = grd.Where(x => x.LoaiBN == 3).Sum(s => s.Slg),
                                TienMG = grd.Where(x => x.LoaiBN == 3).Sum(s => s.SoTien),

                                lgKSK = grd.Where(x => x.LoaiBN == 5).Sum(s => s.Slg),
                                TienKSK = grd.Where(x => x.LoaiBN == 5).Sum(s => s.SoTien),

                                slgKQ = grd.Where(x => x.bKetQua != 0).Sum(s => s.Slg),
                            }
                       ).ToList();

            var rptdata2 = (from item in rptDataw
                            group item by new
                            {
                                _DVuCode = item._DVuCode,
                                _TenDV = item._TenDVu,
                                _DonGia = item._DonGia,                              
                                
                            } into grd
                            select new
                            {
                                grd.Key._DVuCode,
                                grd.Key._TenDV,
                                grd.Key._DonGia,
                                
                                lgNT    = grd.Sum(item => item.lgNT),
                                lgNgT   = grd.Sum(item => item.lgNgT),
                                lgCT    = grd.Sum(item => item.lgCT),
                                lgMG    = grd.Sum(item => item.lgMG),
                                lgKSK   = grd.Sum(item => item.lgKSK),

                                TienNT  = grd.Sum(item => item.TienNT),
                                TienNgT = grd.Sum(item => item.TienNgT),
                                TienCT  = grd.Sum(item => item.TienCT),
                                TienMG  = grd.Sum(item => item.TienMG),
                                TienKSK = grd.Sum(item => item.TienKSK),

                                slgKQ = grd.Sum(item => item.slgKQ),
                            }).ToList();

            List<TK_ThuLaoTH> rptData = new List<TK_ThuLaoTH>();
            foreach (var item in rptdata2)
            {
                rptData.Add(new TK_ThuLaoTH
                {
                    DVuCode = item._DVuCode,
                    TenDVu = item._TenDV,
                    DonGia = item._DonGia,

                    SlgNgTru    = item.lgNgT,
                    SlgNTru     = item.lgNT,
                    SlgCT       = item.lgCT,
                    SlgKSK      = item.lgKSK,
                    SlgMG       = item.lgMG,
                    SlgTongDV   = item.lgNgT
                                + item.lgNT
                                + item.lgCT
                                + item.lgKSK
                                + item.lgMG,

                    TienNgTru   = item.TienNgT,
                    TienNTru    = item.TienNT,
                    TienCT      = item.TienCT,
                    TienKSK     = item.TienKSK,
                    TienMG      = item.TienMG,
                    slgKQ       = item.slgKQ
                });
            }        
            return rptData;
        }

        public static DataTable BC_ThuLao_CT(string tungay, string denngay)
        {
            DataTable dtRS = new DataTable();
           
            dtRS = ThongKeDAO.BC_ThuLao_CT(tungay, denngay);            

            return dtRS;
        }

        public static DataTable BC_ThuLao_Liqui_CT(string tungay, string denngay)
        {
            DataTable dtRS = new DataTable();

            dtRS = ThongKeDAO.BC_ThuLao_Liqui_CT(tungay, denngay);

            return dtRS;
        }

        public static DataTable BC_ThuLao_KQ_CT(string tungay, string denngay
                                                , int LoaiDVu, int LoaiBC, SqlConnection Conn)
        {
            DataTable dtRS = new DataTable();
          
            dtRS = ThongKeDAO.BC_ThuLao_KQ_CT(tungay, denngay, LoaiDVu, LoaiBC, Conn);
           
            return dtRS;
        }

        public static DataTable BC_ThuLao_XN_CT(string tungay, string denngay
                                                , int LoaiDVu, int LoaiBC, SqlConnection Conn)
        {
            DataTable dtRS = new DataTable();

            dtRS = ThongKeDAO.BC_ThuLao_XN_CT(tungay, denngay, LoaiDVu, LoaiBC, Conn);
            if (dtRS.Rows.Count > 0)
            {
                for (int i = 0; i < dtRS.Rows.Count; i++)
                {
                    if (Uit.it_Parse.ToString(dtRS.Rows[i]["NgayKQ"]) != "")
                    {
                        dtRS.Rows[i]["bKQ"] = 1;
                    }
                }
            }
            //dtRS.DefaultView.Sort = "bKQ,SoTieuBan";
            //dtRS = dtRS.DefaultView.ToTable();
            return dtRS;
        }

        public static DataTable BC_TraKQPM(string tungay, string denngay)
        {
            DataTable dtRS = new DataTable();
            string[] arrTen;
            string Ho = "";

            dtRS = ThongKeDAO.BC_TraKQPM(tungay, denngay);
            DateTime curDate = new DateTime();
            int curYear = 0;
            int BNYear = 0;
            if (dtRS.Rows.Count > 0)
            {
                for (int i = 0; i < dtRS.Rows.Count; i++)
			    {
                    if (Uit.it_Parse.ToString(dtRS.Rows[i]["xuatvien"]) != ""
                        && Uit.it_Parse.ToBoolean(dtRS.Rows[i]["luukhohoso"]) == true)
                    {
                        dtRS.Rows[i]["TraKhoHS"] = "X";
                    }
                   dtRS.Rows[i]["SoTien"] = Uit.it_Parse.ToInteger(dtRS.Rows[i]["Tien"]).ToString("0##,##");
                   arrTen = dtRS.Rows[i]["HoTen"].ToString().Split(' ');
                   dtRS.Rows[i]["Ten"] = arrTen[arrTen.Length - 1];
                   Ho = "";
                   for (int k = 0; k < arrTen.Length - 1; k++)
                   {
                       Ho += arrTen[k].ToString() + " ";
                   }
                   dtRS.Rows[i]["HoTen"] = Ho;

                   if (Uit.it_Parse.ToInteger(dtRS.Rows[i]["gioi"]) == 0)
                   {
                       dtRS.Rows[i]["gioitinh"] = "Nữ";
                   }
                   else {
                       dtRS.Rows[i]["gioitinh"] = "Nam";
                   }
                   curDate = Uit.it_Parse.ToDateTime(dtRS.Rows[i]["NgayIn"]);
                   curYear = Uit.it_Parse.ToInteger(curDate.Year);
                   BNYear = Uit.it_Parse.ToInteger(dtRS.Rows[i]["namsinh"]);

                   dtRS.Rows[i]["tuoi"] = curYear - BNYear;
                   dtRS.Rows[i]["tuoi"] = dtRS.Rows[i]["namsinh"].ToString()
                                           + " (" + dtRS.Rows[i]["tuoi"]+")";
                   if (Uit.it_Parse.ToString(dtRS.Rows[i]["NgayTraKQ"]) != "")
                   {
                       dtRS.Rows[i]["ChkTra"] = 1;
                       dtRS.Rows[i]["BKetQua"] = 1;
                       
                   }
                   else                   
                   {
                       dtRS.Rows[i]["BKetQua"] = 0;
                   }
			    }
            }
            return dtRS;
        }

        public static DataTable get_DSTraKQ(string tungay, string denngay, int LoaiBN)
        {
            DataTable dtRS = new DataTable();
            string[] arrTen;
            string Ho = "";

            dtRS = ThongKeDAO.get_DSTraKQ(tungay, denngay,LoaiBN);
            DateTime curDate = new DateTime();
            int curYear = 0;
            int BNYear = 0;
            if (dtRS.Rows.Count > 0)
            {
                for (int i = 0; i < dtRS.Rows.Count; i++)
                {
                    if (Uit.it_Parse.ToString(dtRS.Rows[i]["xuatvien"]) != ""
                        && Uit.it_Parse.ToBoolean(dtRS.Rows[i]["luukhohoso"]) == true)
                    {
                        dtRS.Rows[i]["TraKhoHS"] = "X";
                    }
                    dtRS.Rows[i]["SoTien"] = Uit.it_Parse.ToInteger(dtRS.Rows[i]["Tien"]).ToString("0##,##");
                    arrTen = dtRS.Rows[i]["HoTen"].ToString().Split(' ');
                    dtRS.Rows[i]["Ten"] = arrTen[arrTen.Length - 1];
                    Ho = "";
                    for (int k = 0; k < arrTen.Length - 1; k++)
                    {
                        Ho += arrTen[k].ToString() + " ";
                    }
                    dtRS.Rows[i]["HoTen"] = Ho;

                    if (Uit.it_Parse.ToInteger(dtRS.Rows[i]["gioi"]) == 0)
                    {
                        dtRS.Rows[i]["gioitinh"] = "Nữ";
                    }
                    else
                    {
                        dtRS.Rows[i]["gioitinh"] = "Nam";
                    }
                    curDate = Uit.it_Parse.ToDateTime(dtRS.Rows[i]["NgayIn"]);
                    curYear = Uit.it_Parse.ToInteger(curDate.Year);
                    BNYear = Uit.it_Parse.ToInteger(dtRS.Rows[i]["namsinh"]);

                    dtRS.Rows[i]["tuoi"] = curYear - BNYear;
                    dtRS.Rows[i]["tuoi"] = dtRS.Rows[i]["namsinh"].ToString()
                                            + " (" + dtRS.Rows[i]["tuoi"] + ")";

                    if (Uit.it_Parse.ToString(dtRS.Rows[i]["NgayTraKQ"]) != "")
                    {
                        dtRS.Rows[i]["ChkTra"] = 1;
                        dtRS.Rows[i]["BKetQua"] = 1;
                    }
                    else
                    {
                        dtRS.Rows[i]["BKetQua"] = 0;
                    }

                    dtRS.Rows[i]["GhiChu"] = Uit.it_Font.Vni2Unicode(dtRS.Rows[i]["GhiChu"],false);
                }
            }
            return dtRS;
        }


        public static DataTable get_DSTraKQ_DaNghiNhan(string tungay, string denngay, int LoaiBN)
        {
            DataTable dtRS = new DataTable();
            string[] arrTen;
            string Ho = "";

            dtRS = ThongKeDAO.get_DSTraKQ_DaNghiNhan(tungay, denngay, LoaiBN);
            DateTime curDate = new DateTime();
            int curYear = 0;
            int BNYear = 0;
            if (dtRS.Rows.Count > 0)
            {
                for (int i = 0; i < dtRS.Rows.Count; i++)
                {
                    if (Uit.it_Parse.ToString(dtRS.Rows[i]["xuatvien"]) != ""
                        && Uit.it_Parse.ToBoolean(dtRS.Rows[i]["luukhohoso"]) == true)
                    {
                        dtRS.Rows[i]["TraKhoHS"] = "X";
                    }
                    dtRS.Rows[i]["SoTien"] = Uit.it_Parse.ToInteger(dtRS.Rows[i]["Tien"]).ToString("0##,##");
                    arrTen = dtRS.Rows[i]["HoTen"].ToString().Split(' ');
                    dtRS.Rows[i]["Ten"] = arrTen[arrTen.Length - 1];
                    Ho = "";
                    for (int k = 0; k < arrTen.Length - 1; k++)
                    {
                        Ho += arrTen[k].ToString() + " ";
                    }
                    dtRS.Rows[i]["HoTen"] = Ho;

                    if (Uit.it_Parse.ToInteger(dtRS.Rows[i]["gioi"]) == 0)
                    {
                        dtRS.Rows[i]["gioitinh"] = "Nữ";
                    }
                    else
                    {
                        dtRS.Rows[i]["gioitinh"] = "Nam";
                    }
                    curDate = Uit.it_Parse.ToDateTime(dtRS.Rows[i]["NgayIn"]);
                    curYear = Uit.it_Parse.ToInteger(curDate.Year);
                    BNYear = Uit.it_Parse.ToInteger(dtRS.Rows[i]["namsinh"]);

                    dtRS.Rows[i]["tuoi"] = curYear - BNYear;
                    dtRS.Rows[i]["tuoi"] = dtRS.Rows[i]["namsinh"].ToString()
                                            + " (" + dtRS.Rows[i]["tuoi"] + ")";
                    if (Uit.it_Parse.ToString(dtRS.Rows[i]["NgayTraKQ"]) != "")
                    {
                        dtRS.Rows[i]["ChkTra"] = 1;
                        dtRS.Rows[i]["BKetQua"] = 1;

                    }
                    else
                    {
                        dtRS.Rows[i]["BKetQua"] = 0;
                    }
                }
            }
            return dtRS;
        }

        public static DataTable ChuongTrinhTT(SqlConnection conpk)
        {
            DataTable dtRS = new DataTable();
            dtRS = ThongKeDAO.ChuongTrinhTT(conpk);
            return dtRS;
        }
    }
}
