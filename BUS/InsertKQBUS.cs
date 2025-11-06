using System;
using System.Collections.Generic;
using System.Text;
using DTO;
using DAO;
using System.Data;
using System.Data.SqlClient;
namespace BUS
{
    public class KQBUS
    {
        public static Boolean ins_User(string UserID, string MatKhau, string TenUser, SqlConnection conpk)
        {
            bool ok = false;
            ok = InsertKQDAO.ins_User(UserID, MatKhau, TenUser, conpk);
            return ok;
        }

        public static Boolean InsertKetQua(TTKetQuaDTO tt, SqlConnection conpk)
        {
            bool ok = false;
            tt.KQDaiThe = tt.KQDaiThe == "" ?"":tt.KQDaiThe;
            tt.KQViThe = tt.KQViThe == "" ? "" : tt.KQViThe;
            tt.KetLuan = tt.KetLuan == "" ? "" : tt.KetLuan;

            ok = InsertKQDAO.InsertKetQua(tt, conpk);
           
            return ok;
        }


        public static Boolean InsertKetQuaPAP(TTKetQuaPAPDTO tt, SqlConnection conpk)
        {
            bool ok = false;
            ok = InsertKQDAO.InsertKetQuaPAP(tt, conpk);

            return ok;
        }

        public static Boolean InsertKetQuaPAP_dtl(string SoTieuBan, int IDBenh, int IDNhom, SqlConnection conpk)
        {
            bool ok = false;
            ok = InsertKQDAO.InsertKetQuaPAP_dtl(SoTieuBan, IDBenh, IDNhom, conpk);

            return ok;
        }

        public static Boolean UpdateKetQua(TTKetQuaDTO tt, SqlConnection conpk)
        {
            bool ok = false;

            ok = InsertKQDAO.UpdateKetQua(tt,  conpk);
            return ok;
        }

        public static Boolean UpdateKetQuaPAP(TTKetQuaPAPDTO tt,  SqlConnection conpk)
        {
            bool ok = false;

            ok = InsertKQDAO.UpdateKetQuaPAP(tt, conpk);
            return ok;
        }

        public static Boolean DeleteKQ(string SoTB, SqlConnection conpk)
        {
            bool ok = false;

            ok = InsertKQDAO.DeleteKQ(SoTB, conpk);
            return ok;
        }

        public static Boolean DeleteKQPAP(string SoTieuBan, SqlConnection conpk)
        {
            bool ok = false;
            ok = InsertKQDAO.DeleteKQPAP(SoTieuBan, conpk);
            return ok;
        }

        public static Boolean DeleteKQPAP_dtl(string SoBN, SqlConnection conpk)
        {
            bool ok = false;
            ok = InsertKQDAO.DeleteKQPAP_dtl(SoBN, conpk);
            return ok;
        }

        public static Boolean UpdateXacNhan(string SoBN, string stb, int lan, int TTrang,  SqlConnection conpk)
        {
            bool ok = false;
            ok = InsertKQDAO.UpdateXacNhan(SoBN, stb, lan, TTrang, conpk);
            return ok;
        }

        public static DataTable GetKetQua(string SoBN, string SoHS
                                        , string SoTB,int lan, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            dtKQ = InsertKQDAO.GetKetQua(SoBN, SoHS, SoTB, lan, conpk);
            return dtKQ;
        }

        public static DataTable GetKetQua(string SoTB, int lan, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            dtKQ = InsertKQDAO.GetKetQua(SoTB, lan, conpk);
            return dtKQ;
        }
        public static DataTable GetKetQua(int lan, string SoHS, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            dtKQ = InsertKQDAO.GetKetQua(lan, SoHS ,  conpk);
            return dtKQ;
        }

        public static DataTable GetKetQua(string SoBN, string SoHS, string SoTB, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            dtKQ = InsertKQDAO.GetKetQua(SoBN, SoHS, SoTB, conpk);
            return dtKQ;
        }

        public static DataTable GetKetQuaPAP(string SoBN, string SoHS, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            dtKQ = InsertKQDAO.GetKetQuaPAP(SoBN, SoHS, conpk);
            return dtKQ;
        }

        public static DataTable GetKetQuaPAP_STB(string SoTB, SqlConnection conpk)
        {            
            DataTable dtKQ = new DataTable();
            dtKQ = InsertKQDAO.GetKetQuaPAP_STB(SoTB, conpk);
            return dtKQ;
        }

        public static DataTable GetKetQuaSTB(string SoTB, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            dtKQ = InsertKQDAO.GetKetQuaSTB(SoTB, conpk);
            return dtKQ;
        }

        public static DataTable GetMax(int loai, int nam, int thang, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            dtKQ = InsertKQDAO.GetMax( loai,  nam,  thang, conpk);
            return dtKQ;
        }

        public static Boolean UpdateTraKQ(string SoHS, string SoBN,
                                string DVuCode, string SoTieuBan
                                , string NgayTraKQ, string traibenh, string GhiChu, SqlConnection conpk)
        {
            bool ok = false;

            ok = InsertKQDAO.UpdateTraKQ(SoHS, SoBN,
                                DVuCode, SoTieuBan, NgayTraKQ, traibenh, GhiChu, conpk);
            return ok;
        }

        public static Boolean UpdateGhiChuTraKQ(string SoTieuBan, string SoBN,
                               string GhiChu, SqlConnection conpk)
        {
            bool ok = false;

            ok = InsertKQDAO.UpdateGhiChuTraKQ( SoTieuBan, SoBN, GhiChu, conpk);
            return ok;
        }

        public static DataTable check_User(string UserID, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            dtKQ = InsertKQDAO.check_User(UserID, conpk);
            return dtKQ;
        }

        public static DataTable check_User_MK(string UserID, string MatKhau, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            dtKQ = InsertKQDAO.check_User_MK(UserID, MatKhau, conpk);
            return dtKQ;
        }

        public static Boolean upd_User(string UserID, string MatKhau, string TenUser, SqlConnection conpk)
        {
            bool ok = false;
            ok = InsertKQDAO.upd_User(UserID, MatKhau, TenUser, conpk);
            return ok;
        }
    }
}
