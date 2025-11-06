using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using DTO;
using System.Data.SqlClient;
namespace DAO
{
    public class TTXacNhanDAO
    {
        public static Boolean InsertDaXacNhan(TTXacNhanDTO tt, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_InsertDaXacNhan ";
            sp += String.Format(" {0},{1},{2},{3},{4}"
                                + ",{5},{6},{7},{8},{9}"
                                + ",{10},{11},{12},{13},{14}"
                                + ",{15},{16},{17},{18},{19}"
                                + ",{20},{21},{22},{23},{24}"
                                + ",{25},{26},{27},{28},{29}",
                tt.SoHS, tt.SoBN, tt.SoNV,tt.LoaiBN, tt.HoTen
                , tt.NamSinh, tt.Gioi, tt.NgayLayMau, tt.NgayNhan, tt.ChuanDoan
                , tt.DViChiDinh, tt.PTVien, tt.DVuCode, tt.IDDviTHien,tt.IDBacSiCD
                , tt.Nghe, tt.IDDViGuiMau,tt.SoTien,tt.Diachi ,tt.SoTieuBan
                , tt.Tuoi,tt.ChatBP, tt.DienThoai , tt.NgayGioCDMau, tt.SlgMau
                , tt.DDCoDinhMau, tt.Slg, tt.NgayDongTien, tt.NgayChiDinh, tt.PPMo);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);
            
            return ok;
        }

        public static Boolean DeleteDaXacNhan(string SoTieuBan, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_DeleteDaXacNhanDV ";
            sp += String.Format("'{0}'", @SoTieuBan);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);
            return ok;
        }

        public static DataTable GetMax(int LoaiSo, int Nam, int Thang, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetSoMax ";
            sp += String.Format(" {0},{1},{2}", LoaiSo, Nam, Thang);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static Boolean UpdateMax(int Loai , int Nam, int Thang, int Max, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_UpdateSoMax ";
            sp += String.Format(" {0},{1},{2},{3}", Loai, Nam, Thang, Max);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean Upd_TT_BenhNhan(TTXacNhanDTO tt, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_Upd_DaXacNhan ";
            sp += String.Format(" {0},{1},{2},{3},{4}"
                                + ",{5},{6},{7},{8},{9}"
                                + ",{10},{11},{12},{13},{14}"
                                + ",{15},{16},{17},{18},{19}"
                                + ",{20},{21},{22},{23},{24}",
                tt.HoTen, tt.NamSinh, tt.Gioi, tt.NgayLayMau, tt.NgayNhan
                , tt.ChuanDoan, tt.DViChiDinh, tt.PTVien, tt.DVuCode, tt.IDBacSiCD
                , tt.Nghe, tt.IDDViGuiMau, tt.SoTien, tt.Diachi, tt.SoTieuBan
                , tt.Tuoi, tt.ChatBP, tt.DienThoai, tt.NgayGioCDMau, tt.SlgMau
                , tt.DDCoDinhMau,tt.SoBN, tt.SoHS, tt.SoNV, tt.PPMo);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean del_KQPAP(string SoTieuBan, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_DeleteDaXacNhanDV ";
            sp += String.Format("'{0}'", @SoTieuBan);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);
            return ok;
        }
    }
}
