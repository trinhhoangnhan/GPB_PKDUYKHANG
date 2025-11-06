using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using BUS;
using DevExpress.XtraGrid.Views.Grid;
using System.Data.SqlClient;
using System.Diagnostics;

namespace GPB_PKDUYKHANG
{
    public partial class frm_VietTat : DevExpress.XtraEditors.XtraForm
    {
        public frm_VietTat()
        {
            InitializeComponent();
        }

        public static string _strConnectPK;
        SqlConnection conpk;

        public void getConnectStringPK()
        {
            string _sConnection = Uit.it_Conn.getConnectString("ConnectPhkham");
            _strConnectPK = _sConnection;
        }

        public void CnPKham()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = new SqlConnection();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        private DataRow dr = null;
        private void frm_VietTat_Load(object sender, EventArgs e)
        {
            CnPKham();
            grdVietTat.DataSource = VietTatBUS.GetVietTatAll(conpk);
        }

        bool CheckExitsKey(string Key)
        {
            DataTable dt = (DataTable)grdVietTat.DataSource;
            
            var rs = from row in dt.AsEnumerable()
                     where row["ChuTat"].ToString().Trim().CompareTo(Key)==0
                    select row;
            //var query = dt.AsEnumerable();

            //query = query.Where(r => ((string)r["ChuTat"]).Contains(Key));

            //var queryFinal = from q in query
            //                 select new {FullName = q.Field<string>("ChuTat")};
            //string s = queryFinal.ToString();
            int numrow = 0;
            DataView view = rs.AsDataView();
            
            if (view.Count >0)
            {
                return false;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string Key = "", NoiDung1 = "", NoiDung2 = "", NoiDungU1 = "", NoiDungU2 = "";
                Key = txtTuVietTat.Text.ToLower().Trim();
                NoiDung1 = Uit.it_Font.UnicodeToVNI(txtViThe.Text);
                NoiDung2 = Uit.it_Font.UnicodeToVNI(txtKetLuan.Text);
                NoiDungU1 = txtViThe.Text;
                NoiDungU2 = txtKetLuan.Text;
                if (Key != "" && NoiDung1 != "")
                {
                    if (CheckExitsKey(Key) == false)
                    {
                        XtraMessageBox.Show("[" + Key + "] Đã tồn tại!.");
                        return;
                    }
                    if (VietTatBUS.ThemVietTat(Key, NoiDung1, NoiDung2, NoiDungU1, NoiDungU2, conpk))
                    {
                        XtraMessageBox.Show("Đã thêm thành công .");
                        grdVietTat.DataSource = VietTatBUS.GetVietTatAll(conpk);
                        btnRefet_Click(sender,e);
                    }
                    else
                    {
                        XtraMessageBox.Show("Thêm không thành công .");
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        }
        //Xóa
        private void simXA_Click(object sender, EventArgs e)
        {
            DialogResult rs = XtraMessageBox.Show(
                                 "Bạn có chắc là muốn xóa nội dung viết tắt này không",
                                  "Xóa", MessageBoxButtons.YesNo,
                                  MessageBoxIcon.Warning);
           if (rs == DialogResult.Yes)
           {
               try
               {
                   DataRow dre = gvVietTat.GetFocusedDataRow();
                   if (dre != null)
                   {
                       string Key = Uit.it_SQL.ToSQLString(dre["ChuTat"]);
                       //Key = Uit.it_SQL.ToSQLString(txtTuVietTat.Text);

                       if (VietTatBUS.XoaVietTat(Key, conpk))
                       {
                           gvVietTat.DeleteSelectedRows();
                           XtraMessageBox.Show("Đã xóa .");
                           btnRefet_Click(sender, e);
                       }
                       else
                       {
                           XtraMessageBox.Show("Có lỗi xảy ra, vui lòng thử lại .");
                       }
                   }
               }
               catch (System.Exception ex)
               {
               	
               }
               
           }
        }

        private void simSA_Click(object sender, EventArgs e)
        {
            if (dr != null)
            {
                try
                {                                     
                    string Key = "", NoiDung1 = "", NoiDung2 = "", NoiDungU1 = "", NoiDungU2 = "";
                   
                    Key         = txtTuVietTat.Text.ToLower();
                    NoiDung1 = Uit.it_Font.UnicodeToVNI(txtViThe.Text);
                    NoiDung2 = Uit.it_Font.UnicodeToVNI(txtKetLuan.Text);
                    NoiDungU1 = txtViThe.Text;
                    NoiDungU2 = txtKetLuan.Text;

                    if (VietTatBUS.CapNhatNoiDung(Key, NoiDung1, NoiDung2, NoiDungU1, NoiDungU2, conpk))
                    {
                        XtraMessageBox.Show("Cập nhật thành công .");
                        btnRefet_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(ex.Message);
                }

            }
        }

        public static void DanhSoThuTu(RowIndicatorCustomDrawEventArgs e)
        {
            if (e.Info.IsRowIndicator)
            {
                if (e.RowHandle < 0)
                    e.Info.DisplayText = "";
                else
                    e.Info.DisplayText = (e.RowHandle + 1).ToString();
            }
            else
            {
                e.Info.DisplayText = "STT";
            }
            e.Info.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void grdVietTat_Click(object sender, EventArgs e)
        {
            dr = gvVietTat.GetFocusedDataRow();
            if (dr != null)
            {
                txtTuVietTat.Text = dr["ChuTat"].ToString();
                txtViThe.Text = dr["NoiDung1_uni"].ToString();
                txtKetLuan.Text = dr["NoiDung2_uni"].ToString();
                //txtViThe.Text = Uit.it_Font.VNIToUnicode(dr["NoiDung1"]);
                //txtKetLuan.Text = Uit.it_Font.VNIToUnicode(dr["NoiDung2"]);
            }       
        }

        private void gvVietTat_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            DanhSoThuTu(e);
        }

        private void btnRefet_Click(object sender, EventArgs e)
        {
            frm_VietTat_Load(sender, e);
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.SaveFileDialog saveFileDialog1;
            DataTable dt = (DataTable)grdVietTat.DataSource;

            saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            DialogResult dr = saveFileDialog1.ShowDialog();
            if (dr == DialogResult.OK)
            
                saveFileDialog1.Filter = "All files (*.*) | *.xlsx";
                string path = saveFileDialog1.FileName;
               
                grdVietTat.ExportToXlsx(path);
                Process.Start(path);
        } 
    }
}