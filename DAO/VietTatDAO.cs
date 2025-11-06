using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class VietTatDAO
    {
        public static DataTable GetVietTatAll( SqlConnection conpk)
        {
            string sp = "SELECT					\n"
                    + "	recid					\n"
                    + "	,ChuTat					\n"
                    + "	,NoiDung1				\n"
                    + "	,NoiDung2				\n"
                    + "	,NoiDung1_uni			\n"
                    + "	,NoiDung2_uni			\n"
                    + "	,TinhTrang				\n"
                    + "FROM 					\n"
                    + "	dbo.GPB_VIETTAT	\n"
                    + "WHERE 					\n"
                    + "	TinhTrang =0			\n";
            DataTable dt = null;
            dt = Uit.it_SQL.getDataTable(sp, conpk);
            return dt;
        }

        public static bool CheckExits(string p, SqlConnection conpk)
        {
            //[usp_CheckVietTatKL]
            string sp = "";
            DataTable dt = Uit.it_SQL.getDataTable(sp, conpk);
            if(dt !=null)
            {
                int rowcount = dt.Rows.Count;
                if (rowcount > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool ThemVietTat(string Key, string Value1, string Value2
                                    , string ValueU1, string ValueU2, SqlConnection conpk)
        {
            string sp = "INSERT INTO dbo.GPB_VIETTAT\n"
                    + "(							\n"
                    + "	 ChuTat						\n"
                    + "	,NoiDung1					\n"
                    + "	,NoiDung2					\n"
                    + "	,NoiDung1_uni				\n"
                    + "	,NoiDung2_uni				\n"                  
                    + ")							\n"
                    + "VALUES						\n"
                    + "(							\n"
                    + "	'" + Key + "'				\n"
                    + "	,'" + Value1 + "'			\n"
                    + "	,'" + Value2 + "'			\n"
                    + "	,N'" + ValueU1 + "'		\n"
                    + "	,N'" + ValueU2 + "'			\n"
                    + ")							\n";
           
            return  Uit.it_SQL.ExecuteNonQuery(sp, conpk);
        }


        public static bool XoaVietTat(string Key, SqlConnection conpk)
        {
            string sp = "delete dbo.GPB_VIETTAT	\n"
                   
                    +"WHERE						\n"
                    + "	ChuTat	= " + Key + "   \n";
            return Uit.it_SQL.ExecuteNonQuery(sp, conpk);

        }

        public static bool CapNhatNoiDung(string Key, string Value1, string Value2
                                    , string ValueU1, string ValueU2, SqlConnection conpk)
        {
            string sp = "UPDATE dbo.GPB_VIETTAT	\n"
                    + "SET						\n"
                    + "	 NoiDung1 = '" + Value1 + "'		\n"
                    + "	,NoiDung2 = '" + Value2 + "'		\n"
                    + "	,NoiDung1_uni = N'" + ValueU1 + "'	\n"
                    + "	,NoiDung2_uni = N'" + ValueU2 + "'	\n"
                    + "WHERE					\n"
                    + "	ChuTat	= '" + Key + "'	\n";
              
            return Uit.it_SQL.ExecuteNonQuery(sp, conpk);
        }
    }
}
