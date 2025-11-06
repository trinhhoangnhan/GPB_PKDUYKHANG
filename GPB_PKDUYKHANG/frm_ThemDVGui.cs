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
    public partial class frm_ThemDVGui : DevExpress.XtraEditors.XtraForm
    {
        public frm_ThemDVGui()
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
            
            grdDSDV.DataSource = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            txtHoTenBS.Text = "";
            txtMaDV.Text = "";
            lblFlatDaCo.Text = "0";
        }

        bool CheckExitsKey(string Key)
        {
            DataTable dt = (DataTable)grdDSDV.DataSource;
            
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
                if (lblFlatDaCo.Text == "1")
                {
                    MessageBox.Show("ĐV gửi mẫu này đã tồn tại không thêm mới được!");
                }
                else
                {
                    string sql = "\nINSERT INTO dbo.GPB_DVGUIMAU"
                                + "\n           (MaDonVi              "
                                + "\n           ,TenDonVi           "
                                + "\n           ,LoaiDV         "
                                + "\n           ,NgungSD)         "
                                + "\n     VALUES                    "
                                + "\n           (@MaDonVi             "
                                + "\n           ,@TenDonVi          "
                                + "\n           ,1                  "
                                + "\n           ,0)                 ";

                    using (SqlCommand cmd = new SqlCommand(sql, conpk))
                    {
                        var MaBS_Param = new SqlParameter("MaDonVi", SqlDbType.NVarChar);
                        MaBS_Param.Value = txtMaDV.Text.ToString().ToUpper();
                        var HoaTen_Param = new SqlParameter("TenDonVi", SqlDbType.NVarChar);
                        HoaTen_Param.Value = txtHoTenBS.Text.ToString().ToUpperInvariant(); ;

                        cmd.Parameters.Add(MaBS_Param);
                        cmd.Parameters.Add(HoaTen_Param);
                        var results = cmd.ExecuteNonQuery();

                        if (results == 1)
                        {
                            MessageBox.Show("Thêm đơn vị gửi mẫu thành công!");
                            btnRefet_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Không thêm được ĐV gửi mẫu!");
                        }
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
                                 "Bạn có chắc là muốn xóa nội dung này không",
                                  "Xóa", MessageBoxButtons.YesNo,
                                  MessageBoxIcon.Warning);
           if (rs == DialogResult.Yes)
           {
               try
               {
                   if (lblFlatDaCo.Text == "0")
                    {
                        MessageBox.Show("ĐV gửi mẫu này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string sql = "DELETE FROM [dbo].[GPB_DVGUIMAU] WHERE MaDonVi = @MaDonVi";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var MaBS_Param = new SqlParameter("MaDonVi", SqlDbType.NVarChar);
                            MaBS_Param.Value = txtMaDV.Text.ToString().ToUpper();
                          
                            cmd.Parameters.Add(MaBS_Param);
                           
                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                MessageBox.Show("Xoá ĐV gửi mẫu thành công!");
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Xoá được ĐV gửi mẫu!");
                            }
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
                    if (lblFlatDaCo.Text == "0")
                    {
                        MessageBox.Show("ĐV này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string sql = "\nUPDATE [dbo].[GPB_DVGUIMAU]"
                                     + "\n   SET [TenDonVi] = @TenDonVi "
                                     + "\n WHERE [MaDonVi] = @MaDonVi       ";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var MaBS_Param = new SqlParameter("MaDonVi", SqlDbType.NVarChar);
                            MaBS_Param.Value = txtMaDV.Text.ToString().ToUpper();
                            var HoaTen_Param = new SqlParameter("TenDonVi", SqlDbType.NVarChar);
                            HoaTen_Param.Value = txtHoTenBS.Text.ToString().ToUpperInvariant(); ;

                            cmd.Parameters.Add(MaBS_Param);
                            cmd.Parameters.Add(HoaTen_Param);
                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                MessageBox.Show("Cập nhật thông tin ĐV thành công!");
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Cập nhật thông tin ĐV!");
                            }
                        }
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
            conpk.Close();
            this.Close();
        }

        private void grdVietTat_Click(object sender, EventArgs e)
        {
            dr = gvDSDV.GetFocusedDataRow();
            if (dr != null)
            {
                txtMaDV.Text = dr["MaDonVi"].ToString();
                txtHoTenBS.Text = dr["TenDonVi"].ToString();
                lblFlatDaCo.Text = "1";
            }
            else
            {
                lblFlatDaCo.Text = "0";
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
            DataTable dt = (DataTable)grdDSDV.DataSource;

            saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            DialogResult dr = saveFileDialog1.ShowDialog();
            if (dr == DialogResult.OK)
            
                saveFileDialog1.Filter = "All files (*.*) | *.xlsx";
                string path = saveFileDialog1.FileName;
               
                grdDSDV.ExportToXlsx(path);
                Process.Start(path);
        }

        private void frm_ThemBsCD_FormClosing(object sender, FormClosingEventArgs e)
        {
            conpk.Close();
        }

        private void lblFlatDaCo_TextChanged(object sender, EventArgs e)
        {
            LabelControl lbl = new LabelControl();
            lbl = (LabelControl)sender;
            if (lbl.Text == "0")
            {
                txtMaDV.Enabled = true;
                btnThem.Enabled = true;
                btnUpd.Enabled = false;
                btnXoa.Enabled = false;
            }
            else
            {
                txtMaDV.Enabled = false;
                btnThem.Enabled = false;
                btnUpd.Enabled = true;
                btnXoa.Enabled = true;
            }
        } 
    }
}