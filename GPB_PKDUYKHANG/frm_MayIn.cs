using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DTO;
using BUS;
using System.Configuration;
using System.Reflection;

namespace GPB_PKDUYKHANG
{
    public partial class frm_MayIn : DevExpress.XtraEditors.XtraForm
    {
        public frm_MayIn()
        {
            InitializeComponent();
        }

        private void labelControl1_Click(object sender, EventArgs e)
        {

        }
		
        private void frm_MayIn_Load(object sender, EventArgs e)
        {
            Configuration config
               = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
            foreach (string PrintName in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                cboMayIn.Properties.Items.Add(PrintName);
                cboInMaVach.Properties.Items.Add(PrintName);
            }
            lbTenMay.Text = Uit.it_XML.GetSetting("PrintDoc", config);
            lbmaymavach.Text = Uit.it_XML.GetSetting("PrintBarcode", config);
            txtSlg.Text = Uit.it_XML.GetSetting("NumDoc", config);
        }

        private void bntDongY_Click(object sender, EventArgs e)
        {
            Configuration config
               = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
            if (cboMayIn.Text != "")
            {
                Uit.it_XML.UpdateSetting("PrintDoc", cboMayIn.Text, config);
                lbTenMay.Text = Uit.it_XML.GetSetting("PrintDoc", config);
            }
        }

        private void btnDonYV_Click(object sender, EventArgs e)
        {
            Configuration config
               = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
            if (cboInMaVach.Text != "")
            {
                Uit.it_XML.UpdateSetting("PrintBarcode", cboInMaVach.Text, config);
                lbmaymavach.Text = Uit.it_XML.GetSetting("PrintBarcode", config);
            }
            if (txtSlg.Text != "")
            {
                Uit.it_XML.UpdateSetting("NumDoc", txtSlg.Text, config);
                txtSlg.Text = Uit.it_XML.GetSetting("NumDoc", config);
            }

        }

        private void btnRefect_Click(object sender, EventArgs e)
        {
            frm_MayIn_Load(sender, e);
        }


    }
}