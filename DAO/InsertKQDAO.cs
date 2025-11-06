using System;
using System.Collections.Generic;
using System.Text;
using DTO;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class InsertKQDAO
    {
        public static Boolean InsertKetQua(TTKetQuaDTO tt, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_InsertKQ ";
            sp += String.Format("'{0}',{1},N'{2}',N'{3}',N'{4}'"
                                + ",'{5}','{6}','{7}','{8}'"
                                + ",'{9}','{10}','{11}','{12}'"
                                + ",{13},'{14}','{15}','{16}','{17}',{18}"
                                + ",{19},N'{20}'",
                 tt.SoBN, tt.Lan,tt.KQDaiThe, tt.KQViThe
                 , tt.KetLuan, tt.UrlHinh1, tt.IDBacSiTH, tt.CDate.ToString("yyyy-MM-dd HH:mm:ss"), tt.SoTBan
                 ,tt.IDKTV,tt.LoaiKQ,tt.Host,tt.UserName,tt.SoLam,tt.IDNguoiCat,tt.NgayCat.ToString("yyyy-MM-dd HH:mm:ss")
                 , tt.NgayLenLam.ToString("yyyy-MM-dd HH:mm:ss"), tt.IDPPNhuom, tt.SoLamHM
                 , tt.SoMauCat, tt.GhiChu);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean InsertKetQuaPAP(TTKetQuaPAPDTO tt, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_InsertKQPAP ";
            sp += String.Format("'{0}','{1}','{2}',N'{3}','{4}'"
                                + ",'{5}',{6},'{7}','{8}','{9}','{10}'"
                                + ",N'{11}'",
                                tt.SoBN,tt.SoTBan,tt.SoHS,tt.KetLuan,tt.IDBacSiTH
                                , tt.IDKTV, tt.LoaiBenhPham, tt.Host, tt.UserName, tt.CDate.ToString("yyyy-MM-dd HH:mm:ss"), tt.pDate.ToString("yyyy-MM-dd HH:mm:ss")
                                ,tt.GhiChu);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean InsertKetQuaPAP_dtl(string SoTieuBan, int IDBenh, int IDNhom, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_InsertKQPAP_dtl ";
            sp += String.Format("'{0}',{1},{2}",
                               SoTieuBan, IDBenh, IDNhom);
            ok = Uit.it_SQL.ExecuteNonQuery(sp,  conpk);

            return ok;
        }


        public static Boolean UpdateKetQua(TTKetQuaDTO tt, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_UpdateKQ ";
            sp += String.Format(" '{0}',N'{1}',N'{2}',N'{3}'"
                                + ",'{4}','{5}','{6}','{7}'"
                                +",'{8}','{9}',{10}"
                                +",{11},'{12}','{13}','{14}','{15}','{16}',{17}"
                                + ",{18},N'{19}'",
                 tt.SoBN, tt.KQDaiThe, tt.KQViThe, tt.KetLuan
                , tt.UrlHinh2, tt.IDBacSiTH, tt.CDate.ToString("yyyy-MM-dd HH:mm:ss"), tt.SoTBan
                , tt.Host,tt.UserName,tt.Lan
                , tt.SoLam, tt.IDNguoiCat, tt.NgayCat.ToString("yyyy-MM-dd HH:mm:ss"), tt.NgayLenLam.ToString("yyyy-MM-dd HH:mm:ss"), tt.IDPPNhuom, tt.IDKTV, tt.SoLamHM
                , tt.SoMauCat,tt.GhiChu);
            ok = Uit.it_SQL.ExecuteNonQuery(sp,  conpk);

            return ok;
        }

        public static Boolean UpdateKetQuaPAP(TTKetQuaPAPDTO tt, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_UpdateKQPAP ";
            sp += String.Format("'{0}',N'{1}','{2}','{3}',{4}"
                               + " ,'{5}','{6}','{7}',N'{8}'"
                                ,tt.SoBN,tt.KetLuan,tt.IDBacSiTH,tt.IDKTV,tt.LoaiBenhPham
                                , tt.Host, tt.UserName, tt.pDate.ToString("yyyy-MM-dd HH:mm:ss"), tt.GhiChu);
            ok = Uit.it_SQL.ExecuteNonQuery(sp,  conpk);

            return ok;
        }

        public static Boolean UpdateXacNhan(string SoBN, string stb, int lan, int TTrang, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_UpdateXN ";
            sp += String.Format(" '{0}','{1}',{2},{3}",
                                    SoBN, stb, lan, TTrang);
            ok = Uit.it_SQL.ExecuteNonQuery(sp,  conpk);

            return ok;
        }
        
        public static Boolean DeleteKQ(string SoTB, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_DeleteKQGPB_FNA ";
            sp += String.Format(" '{0}'", SoTB);
            ok = Uit.it_SQL.ExecuteNonQuery(sp,  conpk);
            return ok;
        }

        public static Boolean DeleteKQPAP(string SoTieuBan, SqlConnection conpk)
        {
            bool ok = false;
            string sp = "usp_GPB_DeleteKQPAP ";
            sp += String.Format(" '{0}'", SoTieuBan);
            ok = Uit.it_SQL.ExecuteNonQuery(sp,  conpk);
            return ok;
        }
        public static Boolean DeleteKQPAP_dtl(string SoTieuBan, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_DeleteKQPAP_dtl ";
            sp += String.Format(" '{0}'", SoTieuBan);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);
            return ok;
        }       

        public static DataTable GetKetQua(string SoBN, string SoHS, string SoTB, int lan, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQ ";
            sp += String.Format(" '{0}','{1}','{2}',{3}", SoBN, SoHS,SoTB,lan);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetKetQua(string SoBN, string SoHS, string SoTB, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQAll ";
            sp += String.Format(" '{0}','{1}','{2}'", SoBN, SoHS, SoTB);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetKetQua(string SoTB, int lan, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQ_STB ";
            sp += String.Format(" '{0}',{1}", SoTB,lan);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetKetQua(int lan, string SoHS, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQ_SHS ";
            sp += String.Format(" '{0}',{1}", SoHS, lan);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetKetQuaPAP(string SoBN, string SoHS, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQPAP ";
            sp += String.Format(" '{0}','{1}'", SoBN, SoHS);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }
        
        public static DataTable GetKetQuaPAP_STB(string SoTB, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQPAP_STB ";
            sp += String.Format(" '{0}'", SoTB);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetKetQuaSTB(string SoTB, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQbySTB ";
            sp += String.Format(" '{0}'",SoTB);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetMax(int loai, int nam, int thang, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetSoMax ";
            sp += String.Format(" '{0}','{1}','{2}'", loai, nam, thang);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static Boolean UpdateTraKQ(string SoHS, string SoBN,
                                string DVuCode, string SoTieuBan
                                , string NgayTraKQ, string traibenh, string GhiChu, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "UPDATE dbo.GPB_NHANVATPHAM\n"
                    + "SET 						\n"
                    + "    NgayTraKQ = '" + NgayTraKQ+ "'	\n"
                    + "    ,DVNhanKQ = '" + traibenh + "'	\n"
                    + "    ,GhiChuTraKQ = N'" + GhiChu + "'	\n"   
                    + "WHERE 					\n"
                    + "	 SoHS		= '" + SoHS + "'		\n"
                    + "	AND SoBN		= '" + SoBN + "'		\n"
                    + "	AND DVuCode	= '" + DVuCode + "'		\n"
                    + "	AND SoTieuBan	= '" + SoTieuBan + "'	\n";
       
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean UpdateGhiChuTraKQ(string SoTieuBan, string SoBN,
                               string GhiChu, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "UPDATE dbo.GPB_NHANMAU            \n"
                    + "SET 					                    \n"                   
                    + "    GhiChuTraKQ = N'" + GhiChu + "'	    \n"
                    + "WHERE 					                \n"                   
                    + "	SoBN		    = '" + SoBN + "'		\n"                    
                    + "	AND SoTieuBan	= '" + SoTieuBan + "'	\n";

            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean Upd_PhatHanh(string SoTieuBan, int TinhTrang, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "UPDATE dbo.GPB_KETQUAGPB           \n"
                    + "SET 						            \n"
                    + "    isPhatHanh = " + TinhTrang + "	\n"
                    + "WHERE 					            \n"                   
                    + "	SoTieuBan	= '" + SoTieuBan + "'	\n";

            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean ins_User(string UserID, string MatKhau, string TenUser, SqlConnection conpk)
        {
            bool ok ;

            string sp = "usp_ins_User ";
            sp += String.Format("'{0}','{1}',N'{2}'",
                                UserID, MatKhau, TenUser);
            ok = (bool)Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static DataTable check_User(string UserID, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_check_User ";
            sp += String.Format(" '{0}'", UserID);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable check_User_MK(string UserID, string MatKhau, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_check_User_MK ";
            sp += String.Format(" '{0}','{1}'", UserID, MatKhau);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static Boolean upd_User(string UserID, string MatKhau, string TenUser, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_upd_User ";
            sp += String.Format("'{0}','{1}',N'{2}'",
                                UserID, MatKhau, TenUser);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

    }
}
