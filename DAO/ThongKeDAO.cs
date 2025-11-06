using System;
using System.Data;
using System.Data.SqlClient;
namespace DAO
{
    public class ThongKeDAO
    {
        public static DataTable ThongKeDaXN(string tungay, string denngay, string dviGui)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_ThongKeDaXN ";
            sp += String.Format(" '{0}','{1}','{2}'", tungay, denngay, dviGui);
            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;
        }

        public static DataTable ThongKeDaXN(string tungay, string denngay)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_ThongKeDaXNNgay ";
            sp += String.Format(" '{0}','{1}'", tungay, denngay);
            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;
        }

        public static DataTable TimKetQua(string tungay, string denngay)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetKetQua ";
            sp += String.Format(" '{0}','{1}'", tungay, denngay);
            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;
        }

        //DataTable getData_BC_ThuLao_TH(string tungay, string denngay)
        //{
        //    DataTable dtKQ = new DataTable();
        //    string sp = "";
        //    sp = "SELECT										\n"
        //        + "	xn.DVuCode									\n"
        //        + "	,xn.SoTieuBan								\n"
        //        + "	,xn.SoTien									\n"
        //        + "	,xn.LoaiBN									\n"
        //        + "	,xn.SoNhapVien								\n"
        //        + "	,xn.SoBN									\n"
        //        + "	,kq.Lan										\n"
        //        + "	,kq.LoaiKQ									\n"
        //        + "	,dv.TenDVu									\n"
        //        + "	,xn.CDate									\n"
        //        + "FROM											\n"
        //        + "	GPB_NHANMAU xn							\n"
        //        + "	INNER JOIN GPB_KETQUAGPB kq 				\n"
        //        + "				ON kq.SoBN = xn.SoBN			\n"
        //        + "				AND kq.SoTieuBan = xn.SoTieuBan	\n"
        //        + "	INNER JOIN GPB_DICHVU AS dv 				\n"
        //        + "				ON dv.DVuCode = xn.DVuCode		\n"
        //        + "				AND dv.Xoa	= 0					\n"
        //        + "WHERE 										\n"
        //        + "	kq.CDate		>=	'" + tungay + "'        \n"
        //        + "	AND kq.CDate	<=	'" + denngay + "'		\n"
        //        + "ORDER BY 									\n"
        //        + "	dv.DVuCode									\n"
        //        + "	,xn.SoTien									\n";
        //    dtKQ = Uit.it_SQL.getDataTable(sp);
        //    return dtKQ;
        //}

        public static DataTable BC_ThuLao_TH(string tungay, string denngay, int LoaiDVu, SqlConnection conn)
        {
            ///usp_GPB_BCThuLaoTongHop_All
            DataTable dtKQ = new DataTable();
            string sp = "";
            string Where = "";
          
            if (LoaiDVu == 9)
            {
                Where = "--ALL								\n";
            }
            else
            {
                Where = "AND kq.LoaiDVu =   " + LoaiDVu + "\n";
            }
          
            sp =  "--slg GPB + FNA								\n"
                + "SELECT										\n"
                + "	xn.DVuCode									\n"
                + "	,xn.SoTieuBan								\n"
                + "	,xn.SoTien /xn.Slg	AS DonGia				\n"
                + "	,xn.SoTien 				                    \n"
                + "	,xn.LoaiBN									\n"
                + "	,xn.SoNhapVien								\n"
                + "	,xn.SoBN									\n"
                + "	,xn.Slg									    \n"                
                + "	,kq.Lan										\n"
                + "	,kq.LoaiKQ									\n"
                + "	,dv.TenDVu									\n"
                + "	,xn.CDate									\n"
                + "	,xn.DViChiDinh						        \n"
                + "FROM											\n"
                + "	GPB_NHANMAU xn							\n"
                + "	INNER JOIN GPB_KETQUAGPB kq 				\n"
                + "				ON kq.SoBN = xn.SoBN			\n"
                + "				AND kq.SoTieuBan = xn.SoTieuBan	\n"
                + "	INNER JOIN GPB_DICHVU AS dv 				\n"
                + "				ON dv.DVuCode = xn.DVuCode		\n"
                + "				AND dv.Xoa	= 0					\n"
                + "WHERE 										\n"
                + "	kq.CDate		>=	'" + tungay + "'        \n"
                + "	AND kq.CDate	<=	'" + denngay + "'		\n"
                + "	AND kq.LoaiKQ	<>	3						\n"
                + "	AND LEFT(kq.SoTieuBan,	2)<>'FS'			\n"
                //+ fs
                + "UNION ALL									\n"
                + "SELECT										\n"
                + "	xn.DVuCode									\n"
                + "	,xn.SoTieuBan								\n"
                + "	,xn.SoTien /xn.Slg	AS DonGia				\n"
                + "	,xn.SoTien 				                    \n"
                + "	,xn.LoaiBN									\n"
                + "	,xn.SoNhapVien								\n"
                + "	,xn.SoBN									\n"
                + "	,xn.Slg									    \n"                
                + "	,kq.Lan										\n"
                + "	,kq.LoaiKQ									\n"
                + "	,dv.TenDVu									\n"
                + "	,xn.CDate									\n"
                + "	,xn.DViChiDinh						        \n"
                + "FROM											\n"
                + "	GPB_NHANMAU xn							\n"
                + "	INNER JOIN GPB_KETQUAGPB kq 				\n"
                + "				ON kq.SoBN = xn.SoBN			\n"
                + "				AND kq.SoTieuBan = xn.SoTieuBan	\n"
                + "	INNER JOIN GPB_DICHVU AS dv 				\n"
                + "				ON dv.DVuCode = xn.DVuCode		\n"
                + "				AND dv.Xoa	= 0					\n"
                + "WHERE 										\n"
                + "	kq.CDate		>=	'" + tungay + "'        \n"
                + "	AND kq.CDate	<=	'" + denngay + "'		\n"
                + "	AND kq.LoaiKQ =3							\n"
                + "	AND LEFT(kq.SoTieuBan,	2)='FS'				\n"
                + "	AND kq.Lan =1								\n"
                //pap
                + "UNION ALL									\n"
                + "--slg PAP	                            	\n"
                + "SELECT										\n"
                + "	 xn.DVuCode									\n"
                + "	,xn.SoTieuBan								\n"
                + "	,xn.SoTien /xn.Slg	AS DonGia				\n"
                + "	,xn.SoTien 				                    \n"
                + "	,xn.LoaiBN									\n"
                + "	,xn.SoNhapVien								\n"
                + "	,xn.SoBN									\n"
                
                + "	,xn.Slg									    \n"
                + "	,1 AS Lan									\n"
                + "	,5 AS LoaiKQ								\n"
                + "	,dv.TenDVu									\n"
                + "	,xn.CDate									\n"
                + "	,xn.DViChiDinh						        \n"
                + "												\n"
                + "FROM											\n"
                + "	GPB_NHANMAU xn							\n"
                + "	INNER JOIN GPB_KQBENHPAP kq 				\n"
                + "				ON kq.SoPhieu = xn.SoBN			\n"
                + "				AND kq.SoTieuBan = xn.SoTieuBan	\n"
                + "	INNER JOIN GPB_DICHVU AS dv 				\n"
                + "				ON dv.DVuCode = xn.DVuCode		\n"
                + "				AND dv.Xoa	= 0					\n"
                + "WHERE 										\n"
                + "	kq.CDate		>=	'" + tungay + "'		\n"
                + "	AND kq.CDate	<=	'" + denngay + "'		\n"
                
                + "ORDER BY 									\n"
                + "	DVuCode										\n"
                + "	,SoTien										\n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conn);
           
            return dtKQ;
        }
        public static DataTable BC_ThuLao_TH_ByDoan(string tungay, string denngay, int LoaiDVu)
        {
            ///usp_GPB_BCThuLaoTongHop_All
            DataTable dtKQ = new DataTable();
            string sp = "";
           
            sp = "--slg GPB + FNA								\n"
                + "SELECT										\n"
                + "	xn.DVuCode									\n"
                + "	,xn.SoTieuBan								\n"
                + "	,xn.SoTien /xn.Slg	AS DonGia				\n"
                + "	,xn.SoTien 				                    \n"
                + "	,xn.LoaiBN									\n"
                + "	,xn.SoNhapVien								\n"
                + "	,xn.SoBN									\n"
                + "	,xn.Slg									    \n"
                + "	,kq.Lan										\n"
                + "	,kq.LoaiKQ									\n"
                + "	,dv.TenDVu									\n"
                + "	,xn.CDate									\n"
                + "	,xn.DViChiDinh						        \n"
                + "FROM											\n"
                + "	GPB_NHANMAU xn							\n"
                + "	INNER JOIN GPB_KETQUAGPB kq 				\n"
                + "				ON kq.SoBN = xn.SoBN			\n"
                + "				AND kq.SoTieuBan = xn.SoTieuBan	\n"
                + "	INNER JOIN GPB_DICHVU AS dv 				\n"
                + "				ON dv.DVuCode = xn.DVuCode		\n"
                + "				AND dv.Xoa	= 0					\n"
                + "WHERE 										\n"
                + "	kq.CDate		>=	'" + tungay + "'        \n"
                + "	AND kq.CDate	<=	'" + denngay + "'		\n"
                + "	AND kq.LoaiKQ	<>	3						\n"
                + "	AND LEFT(kq.SoTieuBan,	2)<>'FS'			\n"
                + "	and xn.LoaiBN =4			\n"
                //+ fs
                + "UNION ALL									\n"
                + "SELECT										\n"
                + "	xn.DVuCode									\n"
                + "	,xn.SoTieuBan								\n"
                + "	,xn.SoTien /xn.Slg	AS DonGia				\n"
                + "	,xn.SoTien 				                    \n"
                + "	,xn.LoaiBN									\n"
                + "	,xn.SoNhapVien								\n"
                + "	,xn.SoBN									\n"
                + "	,xn.Slg									    \n"
                + "	,kq.Lan										\n"
                + "	,kq.LoaiKQ									\n"
                + "	,dv.TenDVu									\n"
                + "	,xn.CDate									\n"
                + "	,xn.DViChiDinh						        \n"
                + "FROM											\n"
                + "	GPB_NHANMAU xn							\n"
                + "	INNER JOIN GPB_KETQUAGPB kq 				\n"
                + "				ON kq.SoBN = xn.SoBN			\n"
                + "				AND kq.SoTieuBan = xn.SoTieuBan	\n"
                + "	INNER JOIN GPB_DICHVU AS dv 				\n"
                + "				ON dv.DVuCode = xn.DVuCode		\n"
                + "				AND dv.Xoa	= 0					\n"
                + "WHERE 										\n"
                + "	kq.CDate		>=	'" + tungay + "'        \n"
                + "	AND kq.CDate	<=	'" + denngay + "'		\n"
                + "	AND kq.LoaiKQ =3							\n"
                + "	AND LEFT(kq.SoTieuBan,	2)='FS'				\n"
                + "	AND kq.Lan =1								\n"
                + "	and xn.LoaiBN =4			\n"
                //pap
                + "UNION ALL									\n"
                + "--slg PAP	                            	\n"
                + "SELECT										\n"
                + "	 xn.DVuCode									\n"
                + "	,xn.SoTieuBan								\n"
                + "	,xn.SoTien /xn.Slg	AS DonGia				\n"
                + "	,xn.SoTien 				                    \n"
                + "	,xn.LoaiBN									\n"
                + "	,xn.SoNhapVien								\n"
                + "	,xn.SoBN									\n"

                + "	,xn.Slg									    \n"
                + "	,1 AS Lan									\n"
                + "	,5 AS LoaiKQ								\n"
                + "	,dv.TenDVu									\n"
                + "	,xn.CDate									\n"
                + "	,xn.DViChiDinh						        \n"
                + "												\n"
                + "FROM											\n"
                + "	GPB_NHANMAU xn							\n"
                + "	INNER JOIN GPB_KQBENHPAP kq 				\n"
                + "				ON kq.SoPhieu = xn.SoBN			\n"
                + "				AND kq.SoTieuBan = xn.SoTieuBan	\n"
                + "	INNER JOIN GPB_DICHVU AS dv 				\n"
                + "				ON dv.DVuCode = xn.DVuCode		\n"
                + "				AND dv.Xoa	= 0					\n"
                + "WHERE 										\n"
                + "	kq.CDate		>=	'" + tungay + "'		\n"
                + "	AND kq.CDate	<=	'" + denngay + "'		\n"
                + "	and xn.LoaiBN =4			\n"
                + "ORDER BY 									\n"
                + "	DVuCode										\n"
                + "	,SoTien										\n";
            dtKQ = Uit.it_SQL.getDataTable(sp);

            return dtKQ;
        }
        public static DataTable BC_ThuLao_Liqui_TH(string tungay, string denngay)
        {
            ///usp_GPB_BCThuLaoTongHop_All
            DataTable dtKQ = new DataTable();
            string sp = "";

            sp = "usp_GPB_BCThuLaoTongHop_TP18 ";
            sp += String.Format(" '{0}','{1}'", tungay, denngay);
           
            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;
        }

        public static DataTable BC_ThuLao_THXN(string tungay, string denngay, SqlConnection Conn)
        {
            DataTable dtKQ = new DataTable();
            string sp = "";
            //string sp = "usp_GPB_BCThuLaoTongHopXN ";
            //sp += String.Format(" '{0}','{1}'", tungay, denngay);

            sp = "SELECT									\n"
                + "	xn.DVuCode								\n"
                + "	,xn.SoTieuBan							\n"
                + "	,xn.SoTien 			                    \n"
                + "	,xn.SoTien      	AS DonGia			\n"
                + "	,xn.LoaiBN								\n"
                + "	,xn.SoNhapVien							\n"
                + "	,xn.SoBN								\n"
                + "	,xn.Slg								    \n"
                + "	,dv.TenDVu								\n"
                + "	,xn.CDate								\n"
                + "	,xn.bKetQua1							\n"
                + "FROM										\n"
                + "	GPB_NHANMAU xn						\n"
                + "	INNER JOIN GPB_DICHVU AS dv 			\n"
                + "				ON dv.DVuCode = xn.DVuCode	\n"
                + "				AND dv.Xoa	= 0				\n"
                + "WHERE 									\n"
                + "	xn.CDate		>=	'" + tungay + "'	\n"
                + "	AND xn.CDate	<=	'" + denngay + "'	\n"
                + "ORDER BY 								\n"
                + "	dv.DVuCode								\n";
            dtKQ = Uit.it_SQL.getDataTable(sp, Conn);
            return dtKQ;
        }

        public static DataTable BC_ThuLao_Liqui_CT(string tungay, string denngay)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_BCThuLao_KQ_CT_TP18 ";
            sp += String.Format(" '{0}','{1}'", tungay, denngay);
            
            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;
        }

        public static DataTable BC_ThuLao_CT(string tungay, string denngay)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_BCThuLao_CT ";
            sp += String.Format(" '{0}','{1}'", tungay, denngay);

            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;
        }

        public static DataTable BC_ThuLao_KQ_CT(string tungay, string denngay
                                                , int LoaiDVu, int LoaiBC, SqlConnection Conn)
        {
            DataTable dtKQ = new DataTable();
            string sp = "";
                         
            if (LoaiDVu == 9)
            {
                sp = "usp_GPB_BCThuLao_KQ_CT_All ";
                sp += String.Format(" '{0}','{1}'", tungay, denngay);
            }
            else
            {
                sp = "usp_GPB_BCThuLao_KQ_CT  ";
                sp += String.Format(" '{0}','{1}', {2}", tungay, denngay, LoaiDVu);
            }           

            dtKQ = Uit.it_SQL.getDataTable(sp, Conn);
            dtKQ.DefaultView.Sort = "SoTieuBan";
            dtKQ = dtKQ.DefaultView.ToTable();
            return dtKQ;
        }

        public static DataTable BC_ThuLao_XN_CT(string tungay, string denngay
                                                , int LoaiDVu, int LoaiBC, SqlConnection Conn)
        {
            DataTable dtKQ = new DataTable();
            string sp = "";

            if (LoaiDVu == 9)
            {
                sp = "usp_GPB_BCThuLao_KQXN_CT_All ";
                sp += String.Format(" '{0}','{1}'", tungay, denngay);
            }
            else
            {
                sp = "usp_GPB_BCThuLao_KQXN_CT  ";
                sp += String.Format(" '{0}','{1}', {2}", tungay, denngay, LoaiDVu);
            }

            dtKQ = Uit.it_SQL.getDataTable(sp, Conn);
            //dtKQ.DefaultView.Sort = "SoTieuBan";
            //dtKQ = dtKQ.DefaultView.ToTable();
            return dtKQ;
        }

        public static DataTable BC_ThuLaoCatLanh_KTV(string tungay, string denngay)
        {
            DataTable dtKQ = new DataTable();
            string sp = " "
                + "SELECT                             \n"
                + "	xn.SoHS                           \n"
                + "	,xn.SoBN                          \n"
                + "	,xn.DVuCode                       \n"
                + "	,xn.SoTieuBan                     \n"
                + "	,xn.HoTen                         \n"
                + "	,xn.NamSinh                       \n"
                + "	,xn.CDate	                      \n"
                + "	,dv.DonGia                        \n"
                + "	, 1 AS Slg	                      \n"
                + "	,ktv.HoTen    AS BS               \n"
                + "FROM GPB_NHANMAU AS xn         \n"
                + "	INNER JOIN GPB_PHANLOAIDVU AS pl  \n"
                + "								ON pl.DVuCode = xn.DVuCode     \n"
                + "								AND pl.IDLoai = 1	           \n"
                + "	INNER JOIN GPB_DICHVU AS dv                                \n"
                + "						ON dv.DVuCode = xn.DVuCode             \n"
                + "	INNER JOIN GPB_KETQUAGPB AS kq                             \n"
                + "							ON kq.SoBN = xn.SoBN               \n"
                + "							AND kq.SoTieuBan = xn.SoTieuBan    \n"
                + "							AND kq.Lan = 1                     \n"
                + "	INNER JOIN GPB_KTV AS ktv ON ktv.IDKTV = kq.IDKTV          \n"
                + "WHERE            	                                       \n"
                + " kq.CDate >= '" + tungay + "'	                           \n"
                + " AND kq.CDate <= '" + denngay + "'	                           \n"
                + "ORDER BY kq.CDate	                                       \n";
           
            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;
        }

        public static DataTable BC_ThuLaoCatLanh_BS(string tungay, string denngay)
        {
            DataTable dtKQ = new DataTable();
            string sp = " "
                + "SELECT                             \n"
                + "	xn.SoHS                           \n"
                + "	,xn.SoBN                          \n"
                + "	,xn.DVuCode                       \n"
                + "	,xn.SoTieuBan                     \n"
                + "	,xn.HoTen                         \n"
                + "	,xn.NamSinh                       \n"
                + "	,xn.CDate	                      \n"
                + "	,dv.DonGia                        \n"
                + "	, 1 AS Slg	                      \n"
                + "	,bs.HoTen AS BS                   \n"
                + "FROM GPB_NHANMAU AS xn         \n"
                + "	INNER JOIN GPB_PHANLOAIDVU AS pl  \n"
                + "								ON pl.DVuCode = xn.DVuCode     \n"
                + "								AND pl.IDLoai = 1	           \n"
                + "	INNER JOIN GPB_DICHVU AS dv                                \n"
                + "						ON dv.DVuCode = xn.DVuCode             \n"
                + "	INNER JOIN GPB_KETQUAGPB AS kq                             \n"
                + "							ON kq.SoBN = xn.SoBN               \n"
                + "							AND kq.SoTieuBan = xn.SoTieuBan    \n"
                + "							AND kq.Lan = 1                     \n"
                + "	INNER JOIN utb_DM_BACSI AS bs ON bs.IDBS = kq.IDBacSiTH    \n"
                + "WHERE            	                                       \n"
                + " kq.CDate    >= '" + tungay + "'	                           \n"
                + " AND kq.CDate <= '" + denngay + "'	                       \n"
                + "ORDER BY kq.CDate	                                       \n";

            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;
        }

        public static DataTable get_DSTraKQ(string tungay, string denngay, int LoaiBN)
        {
            DataTable dtKQ = new DataTable();
           string sp = "";
            if(LoaiBN ==2)
                sp = "usp_GPB_GetDSTraKQ_NT '" + tungay + "','" + denngay + "'";
            else
                sp = "usp_GPB_GetDSTraKQ_NgT '" + tungay + "','" + denngay + "'";

            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;
        }

        public static DataTable get_DSTraKQ_DaNghiNhan(string tungay, string denngay, int LoaiBN)
        {
            DataTable dtKQ = new DataTable();
            string sp = "";
            if (LoaiBN == 2)
                sp = "usp_GPB_GetDSTraKQ_DaNghiNhan_NT '" + tungay + "','" + denngay + "'";
            else
                sp = "usp_GPB_GetDSTraKQ_DaNghiNhan_NgT '" + tungay + "','" + denngay + "'";

            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;

        }
        public static DataTable BC_TraKQPM(string tungay, string denngay)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT													\n"
                        + "	xn.SoHS      											\n"
                        + "	, xn.SoBN 												\n"
                        + "	, xn.SoNhapVien      									\n"
                        + "	, xn.HoTen												\n"
                        + "	, ''			AS Ten 									\n"
                        + "	, xn.NamSinh      										\n"
                        + "	, '' AS tuoi      										\n"
                        + "	, xn.SoTien   AS Tien   								\n"
                        + "	, xn.GioiTinh	AS gioi									\n"
                        + "	, ''			AS gioitinh								\n"
                        + "	, ''  AS SoTien      									\n"
                        + "	, dv2.MaDonVi AS maDVGM  								\n"
                        + "	, dv2.TenDonVi AS dvGuiMau  							\n"
                        + "	, xn.DVuCode    										\n"
                        + "	, xn.SoTieuBan  										\n"
                        + "	, xn.CDate   											\n"
                        + "	, xn.NgayTraKQ   										\n"
                        + "	, xn.bKetQua1											\n"
                        + "	, 0 AS ChkTra  											\n"
                        + "	, 0 AS BKetQua  										\n"
                        + "	, nv.traibenh											\n"
                        + "	, dv3.TenDonVi AS Curtraibenh							\n"
                        + "	, nv.xuatvien											\n"
                        + "	, nv.luukhohoso  										\n"
                        + "	, '' TraKhoHS  											\n"
                        + "	, GETDATE() NgayIn  									\n"
                        + "	, ROW_NUMBER() over (order by (select 1)) as STT		\n"
                        + "	, xn.DVNhanKQ		\n"
                        + "FROM														\n"
                        + "	GPB_NHANMAU				xn							\n"
                        + "	INNER JOIN  GPB_DVGUIMAU	dv2							\n"
                        + "			ON	xn.IDDViGuiMau	= dv2.MaDonVi				\n"
                        + "	INNER JOIN  GPB_PHANLOAIDVU	pl							\n"
                        + "			ON	xn.DVuCode		= pl.dvucode				\n"
                        + "	INNER JOIN  GPB_LOAI		lo							\n"
                        + "			ON	xn.DVuCode		= pl.dvucode				\n"
                        + "			AND pl.IDLoai		= lo.IDLoai					\n"
                        + "	LEFT JOIN  [umcdb01.umc.local\\umcdb01].phkham.dbo.nhapvien  nv	WITH (NOLOCK)\n"
                        + "			ON	nv.sonhapvien	= xn.SoNhapVien				\n"
                        + "			AND nv.sohs			= xn.SoHS					\n"
                        + "	LEFT JOIN  uvw_HIS_DonVi	dv3							\n"
                        + "			ON	nv.traibenh		= dv3.MaDonVi				\n"
                        + " WHERE													\n"
                        + "	 xn.NgayTraKQ		>= '" + tungay + "'			        \n"
                        + "	AND xn.NgayTraKQ	    <= '" + denngay + "'		    \n"
                        + "	AND xn.LoaiBN	= 2 									\n"
                        + "ORDER BY 													\n"
                        + "	nv.traibenh											    \n"
                        + "	,xn.SoTieuBan											\n";

            dtKQ = Uit.it_SQL.getDataTable(sp);
            return dtKQ;
        }

        public static DataTable ChuongTrinhTT(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string Sql = "SELECT distinct								\n"
                        + "	dmdv.MoTa AS tendonvi						\n"
                        + "	, CT.MoTa									\n"
                        //+ "	, CT.MoTa			MoTaCT						\n"
                        + "	, dmdv.MoTa + ' (' + CT.MoTa + ')'	MoTaCT	\n"
                        + "	, dmdv.RID  AS madonvi						\n"
                        + "	,CAST(dmdv.RID AS varchar(10)) AS Smadonvi	\n"
                        + "FROM 										\n"
                        + "	KSK.dbo.ChuongTrinhDonViTaiTro dv 			\n"
                        + "	INNER JOIN KSK.dbo.DM_ChuongTrinhTaiTro	CT	\n"
                        + "			ON CT.RID =	DV.RIDDonViTaiTro		\n"
                        + "	LEFT JOIN ksk.dbo.DM_DonViTaiTro dmdv 		\n"
                        + "			ON dmdv.RID = dv.RIDDonViTaiTro		\n"
                        + "order by  dmdv.RID 	\n";
            dtKQ = Uit.it_SQL.getDataTable(Sql, conpk);
            return dtKQ;
        }
    }
}
