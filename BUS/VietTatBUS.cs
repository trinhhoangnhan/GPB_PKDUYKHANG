using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DAO;
using System.Data.SqlClient;
namespace BUS
{
    public class VietTatBUS
    {
        public static DataTable GetVietTatAll( SqlConnection conpk)
        {
            return VietTatDAO.GetVietTatAll(  conpk);
        }
       
        public static bool ThemVietTat(string Key, string Value1, string Value2
                                    , string ValueU1, string ValueU2, SqlConnection conpk)
        {           
            return VietTatDAO.ThemVietTat(Key, Value1, Value2, ValueU1, ValueU2, conpk);
            
        }

        public static bool XoaVietTat(string id, SqlConnection conpk)
        {
            return VietTatDAO.XoaVietTat(id, conpk);
        }

        public static bool CapNhatNoiDung(string Key, string Value1, string Value2
                                    , string ValueU1, string ValueU2, SqlConnection conpk)
        {
            bool ok = false;
            ok = VietTatDAO.CapNhatNoiDung(Key, Value1, Value2, ValueU1, ValueU2, conpk);
            return ok;
            
        }

        
    }
}
