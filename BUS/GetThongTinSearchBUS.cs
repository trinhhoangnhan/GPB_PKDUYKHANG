using System;
using System.Collections.Generic;
using System.Text;
using DTO;
using DAO;
using System.Data;
using System.Data.SqlClient;
namespace BUS
{
    public class GetThongTinSearchBUS
    {
        public static DataTable GetThongTinSearch(GetThongTinSearchDTO tt, int nLoaiBN, SqlConnection ConnName)
        {
            DataTable dtKQ = new DataTable();
            switch (nLoaiBN)
            {
                //case 1://ngoai tru -- THUNGAN
                //    {
                //        dtKQ = GetThongTinSearchDAO.SearchNgoaiTru(tt, ConnName);
                     
                //        break;
                //    }
                //case 2://noi tru -- phkham
                //    {
                //        dtKQ = GetThongTinSearchDAO.SearchNoiTru(tt, ConnName);
                       
                //        break;
                //    }
                //case 3://mien giam -- phkham
                //    {
                //        dtKQ = DAO.GetThongTinSearchDAO.SearchChuongTrinh(tt, ConnName, 1);
                //        break;
                //    }
                //case 4://chuong trinh -- phkham
                //    {
                //        dtKQ = DAO.GetThongTinSearchDAO.SearchChuongTrinh(tt, ConnName, 2);
                //        break;
                //    }
                //case 5://KSK -- phkham
                //    {
                //        dtKQ = GetThongTinSearchDAO.SearchKSK(tt, ConnName);
                       
                //        break;
                //    }
            } 
            if (dtKQ != null)
            {
                for (int i = 0; i < dtKQ.Rows.Count; i++)
                {
                    dtKQ.Rows[i]["tendvu"] =
                        Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["tendvu"].ToString());
                    if (nLoaiBN == 5)//KSK
                    {
                        dtKQ.Rows[i]["tendonvi"] =
                            Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["tendonvi"].ToString());
                    }
                    else if (nLoaiBN == 2 )//noi tru
                    {
                        dtKQ.Rows[i]["chandoan"] =
                            Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["chandoan"].ToString());
                        dtKQ.Rows[i]["PPMo"] =
                            Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["PPMo"].ToString());
                        dtKQ.Rows[i]["chatbp"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["chatbp"].ToString());
                    }
                    else
                    {
                        dtKQ.Rows[i]["chandoan"] = dtKQ.Rows[i]["chandoan"].ToString();
                        dtKQ.Rows[i]["tendonvi"] = dtKQ.Rows[i]["tendonvi"].ToString();
                        dtKQ.Rows[i]["chatbp"] = dtKQ.Rows[i]["chatbp"].ToString();
                    }

                    //if (dtKQ.Rows[i]["Ngaycdmau"].ToString()== "")//KSK
                    //{
                    //    dtKQ.Rows[i]["NgGioCoDinh"] = "";
                    //}
                    //else if (dtKQ.Rows[i]["gioCDBP"].ToString() == "")//KSK
                    //{
                    //    dtKQ.Rows[i]["NgGioCoDinh"] = dtKQ.Rows[i]["Ngaycdmau"].ToString();
                    //}
                    //else
                    //{
                    //    dtKQ.Rows[i]["NgGioCoDinh"] = 
                    //        Convert.ToDateTime(dtKQ.Rows[i]["Ngaycdmau"].ToString()).ToString("yyyy-MM-dd")
                    //        + " "+dtKQ.Rows[i]["gioCDBP"].ToString();
                    //}

                    if ((Boolean)dtKQ.Rows[i]["gioi"])
                    {
                        dtKQ.Rows[i]["gioitinh"] = "Nam";
                    }
                    else
                    {
                        dtKQ.Rows[i]["gioitinh"] = "Nữ";
                    }
                    int namsinh = Convert.ToInt32(dtKQ.Rows[i]["namsinh"]);

                    dtKQ.Rows[i]["tuoi"] = DateTime.Today.Year - namsinh;
                    dtKQ.Rows[i]["Nghe"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["Nghe"].ToString());
                    
                }
            }        
           
            return dtKQ;
        }

        public static DataTable GetMDDungDichCD(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetMDDungDichCD(conpk);
        }

      
        public static DataTable GetDSDaXacNhan(string tungay, string denngay,
                                                int nLoaiBN, int kq, SqlConnection connName)
        {
            DataTable dtKQ = new DataTable();
                       
            dtKQ = DAO.GetThongTinSearchDAO.SearchDaXacNhan(tungay, denngay,
                                                            nLoaiBN, kq, connName );
            if (dtKQ != null)
            {
                for (int i = 0; i < dtKQ.Rows.Count; i++)
                {
                    if ((Boolean)dtKQ.Rows[i]["gioi"])
                    {
                        dtKQ.Rows[i]["gioitinh"] = "Nam";
                    }
                    else
                    {
                        dtKQ.Rows[i]["gioitinh"] = "Nữ";
                    }
                    int namsinh = Convert.ToInt32(dtKQ.Rows[i]["namsinh"]);
                    dtKQ.Rows[i]["tuoi"] = DateTime.Today.Year - namsinh;
                    dtKQ.Rows[i]["tendvu"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["tendvu"].ToString());

                }
            }
            return dtKQ;
        }

        public static DataTable SearchDaXacNhanBySoTB(string SoTieuBan, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            dtKQ = DAO.GetThongTinSearchDAO.SearchDaXacNhanBySoTB(SoTieuBan, conpk);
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
                    int namsinh = Convert.ToInt32(dtKQ.Rows[i]["namsinh"]);
                    dtKQ.Rows[i]["tuoi"] = DateTime.Today.Year - namsinh;
                    dtKQ.Rows[i]["tendvu"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["tendvu"].ToString());
                }
            }
            return dtKQ;
        }

        public static DataTable GetDSPPNhuom( SqlConnection conpk)
        {
            return DAO.GetThongTinSearchDAO.GetDSPPNhuom(conpk);
        }

        public static DataTable SearchPhanLoaiDV(string DVuCode, SqlConnection conpk)
        {
            return DAO.GetThongTinSearchDAO.SearchPhanLoaiDV( DVuCode,conpk);
        }
        
        public static DataTable SearchDSBacSi(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.SearchDSBacSi(conpk);
        }

        public static DataTable SearchDSNguoiCatLoc(SqlConnection conpk)
        {
            DataTable dtrs =  GetThongTinSearchDAO.SearchDSBacSi(conpk);
            DataTable dtktv = GetThongTinSearchDAO.SearchDSKTV(conpk);
            dtrs.Merge(dtktv);
            return dtrs;
        }

        public static DataTable SearchDSBacSiCD(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.SearchDSBacSiCD(conpk);
        }

        public static DataTable GetDsBSi_ALLBV(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetDsBSi_ALLBV(conpk);
        }

        public static DataTable SearchDSKTV(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.SearchDSKTV(conpk);
        }

        public static DataTable SearchPPMo(SqlConnection conpk)
        {
            DataTable dt = GetThongTinSearchDAO.SearchPPMo(conpk);
           
            return dt;
        }

        public static DataTable SearchDonViGuiMau(SqlConnection conpk)
        {           
            return GetThongTinSearchDAO.SearchDonViGuiMau(conpk);
        }

        public static DataTable SearchDonVi(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.SearchDonVi(conpk);
        }

        public static DataTable GetDsBenhPAP(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetDsBenhPAP(conpk);
        }

        public static DataTable GetURLHinh(string MaThamSo, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetURLHinh( MaThamSo ,conpk);
        }

        public static DataTable GetDMDichVu( SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetDMDichVu(conpk);
        }
        public static DataTable GetDMDichVu_ByMa(string DVuCode, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetDMDichVu_ByMa( DVuCode, conpk);
        }

    }
}
