using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using DTO;
using System.Data.SqlClient;
namespace DAO
{
    public class GetThongTinSearchDAO
    {
        public static DataTable SearchNgoaiTru(GetThongTinSearchDTO tt, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBenhNhanNgTru ";
            sp += String.Format(" '{0}','{1}'",
                                tt.STuNgay, tt.SDenNgay);
            dtKQ = Uit.it_SQL.getDataTable(sp,conpk);
            return dtKQ;
        }

        public static DataTable GetMDDungDichCD(SqlConnection connName)
        {
            DataTable dtKQ = new DataTable();
            string sp = "GetMDDungDichCD ";
            dtKQ = Uit.it_SQL.getDataTable(sp, connName);
            return dtKQ;
        }

        /// <summary>
        /// Get DS da xac nhan
        /// </summary>
        /// <param name="tungay">tu ngay</param>
        /// <param name="denngay">den ngay</param>
        /// <param name="nLoaiBN">loai benh nhan</param>
        /// <param name="kq">0: chua co kq; 1: da co kq</param>        
        /// <returns></returns>
        public static DataTable SearchDaXacNhan(string tungay, string denngay,
                                                int nLoaiBN, int kq, SqlConnection connName)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsDaNhan ";
            sp += String.Format(" '{0}','{1}',{2},{3}",
                                tungay, denngay, nLoaiBN,kq);
            dtKQ = Uit.it_SQL.getDataTable(sp, connName);
            return dtKQ;
        }

        public static DataTable SearchDaXacNhanBySoTB(string SoTieuBan,SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsDaNhanBySoTB ";
            sp += String.Format(" '{0}'", SoTieuBan);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }
        public static DataTable GetDSPPNhuom(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT [IDPPNhuom]				   \n"
                        + "      ,[TenPPNhuom]				   \n"
                        + "FROM [dbo].[GPB_DM_PPNHUOM]		   \n"
                        + "WHERE [TinhTrang] = 0 \n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }



        public static DataTable SearchPhanLoaiDV(string DVuCode, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDV ";
            sp += String.Format(" '{0}'", DVuCode);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable SearchDSBacSi(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBSi ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }
        
        public static DataTable SearchDSBacSiCD(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBSiCD ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDsBSi_ALLBV(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBSi_ALLBV ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable SearchDSKTV(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsKTV ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable SearchPPMo(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetPPMo ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable SearchDonViGuiMau(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_DonViGuiMau ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable SearchDonVi(SqlConnection conpk)
        {
         
            DataTable dt2 = new DataTable();
        
            string sp2 = "SELECT                          \n"
                        + "	[MaDonVi]                     \n"
                        + "	,[TenDonVi]                   \n"                       
                        + "FROM                            \n"
                        + "	[dbo].[GPB_DVGUIMAU] \n"
                        + "WHERE                           \n"
                        //+ "	LoaiDV =2                     \n"
                        + "	 NgungSD =0                \n";
            dt2 = Uit.it_SQL.getDataTable(sp2, conpk);
            
            return dt2;
        }


        public static DataTable GetDsBenhPAP(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBenhPAP ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetURLHinh(string MaThamSo, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT                        \n"
                        + "	[MaThamSo]                  \n"
                        + "    ,[MoTa]                   \n"
                        + "    ,[GiaTri]                 \n"
                        + "    ,[ChuongTrinh]            \n"
                        + "    ,[GhiChu]                 \n"
                        + "FROM                          \n"
                        + "	[dbo].[utb_SYS_ThamSo]      \n"
                        + "WHERE                         \n"
                        + "	MaThamSo ='" + MaThamSo + "' \n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDMDichVu(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT 								\n"
                        + "	dv.DVuCode,							\n"
                        + "	dv.TenDVu,							\n"
                        + "	dv.DonGia							\n"
                        + "FROM 								\n"
                        + "	dbo.GPB_DICHVU dv			\n"
                        + "	INNER JOIN dbo.GPB_PHANLOAIDVU pl	\n"
                        + "		ON dv.DVuCode = pl.dvucode		\n"
                        + "WHERE 								\n"
                        //+ "	pl.IDLoai IN (7,8)					\n"
                        + "	 dv.Xoa =0						\n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDMDichVu_ByMa(string DVuCode, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT 								\n"
                        + "	dv.DVuCode,							\n"
                        + "	dv.TenDVu,							\n"
                        + "	dv.DonGia							\n"
                        + "FROM 								\n"
                        + "	dbo.GPB_DICHVU dv			        \n"
                        + "	INNER JOIN dbo.GPB_PHANLOAIDVU pl	\n"
                        + "		ON dv.DVuCode = pl.dvucode		\n"
                        + "WHERE 								\n"
                        + "	 dv.Xoa =0						    \n"
                        + "	 AND dv.DVuCode = '"+ DVuCode + "'    \n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }
    }
}
