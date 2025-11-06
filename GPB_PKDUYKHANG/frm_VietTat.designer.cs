namespace GPB_PKDUYKHANG
{
    partial class frm_VietTat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grdVietTat = new DevExpress.XtraGrid.GridControl();
            this.gvVietTat = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemMemoEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.btnThem = new DevExpress.XtraEditors.SimpleButton();
            this.simSA = new DevExpress.XtraEditors.SimpleButton();
            this.txtTuVietTat = new DevExpress.XtraEditors.TextEdit();
            this.txtViThe = new DevExpress.XtraEditors.MemoEdit();
            this.labTVi = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.simXA = new DevExpress.XtraEditors.SimpleButton();
            this.btnThoat = new DevExpress.XtraEditors.SimpleButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.btnRefet = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.txtKetLuan = new DevExpress.XtraEditors.MemoEdit();
            this.btnExcel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdVietTat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvVietTat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTuVietTat.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtViThe.Properties)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtKetLuan.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // grdVietTat
            // 
            this.grdVietTat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdVietTat.Location = new System.Drawing.Point(2, 2);
            this.grdVietTat.MainView = this.gvVietTat;
            this.grdVietTat.Name = "grdVietTat";
            this.grdVietTat.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemMemoEdit1});
            this.grdVietTat.Size = new System.Drawing.Size(1000, 392);
            this.grdVietTat.TabIndex = 0;
            this.grdVietTat.TabStop = false;
            this.grdVietTat.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvVietTat});
            this.grdVietTat.Click += new System.EventHandler(this.grdVietTat_Click);
            // 
            // gvVietTat
            // 
            this.gvVietTat.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn4});
            this.gvVietTat.GridControl = this.grdVietTat;
            this.gvVietTat.IndicatorWidth = 40;
            this.gvVietTat.Name = "gvVietTat";
            this.gvVietTat.OptionsBehavior.AutoExpandAllGroups = true;
            this.gvVietTat.OptionsBehavior.Editable = false;
            this.gvVietTat.OptionsCustomization.AllowRowSizing = true;
            this.gvVietTat.OptionsView.RowAutoHeight = true;
            this.gvVietTat.OptionsView.ShowAutoFilterRow = true;
            this.gvVietTat.OptionsView.ShowGroupPanel = false;
            this.gvVietTat.RowHeight = 25;
            this.gvVietTat.CustomDrawRowIndicator += new DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventHandler(this.gvVietTat_CustomDrawRowIndicator);
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "gridColumn1";
            this.gridColumn1.FieldName = "recid";
            this.gridColumn1.Name = "gridColumn1";
            // 
            // gridColumn2
            // 
            this.gridColumn2.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 9F);
            this.gridColumn2.AppearanceCell.Options.UseFont = true;
            this.gridColumn2.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridColumn2.AppearanceHeader.Options.UseFont = true;
            this.gridColumn2.Caption = "Chữ Tắt";
            this.gridColumn2.FieldName = "ChuTat";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            this.gridColumn2.Width = 55;
            // 
            // gridColumn3
            // 
            this.gridColumn3.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 9F);
            this.gridColumn3.AppearanceCell.Options.UseFont = true;
            this.gridColumn3.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridColumn3.AppearanceHeader.Options.UseFont = true;
            this.gridColumn3.Caption = "Vi thể";
            this.gridColumn3.ColumnEdit = this.repositoryItemMemoEdit1;
            this.gridColumn3.FieldName = "NoiDung1_uni";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 1;
            this.gridColumn3.Width = 402;
            // 
            // repositoryItemMemoEdit1
            // 
            this.repositoryItemMemoEdit1.Name = "repositoryItemMemoEdit1";
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Kết luận";
            this.gridColumn4.FieldName = "NoiDung2_uni";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 2;
            this.gridColumn4.Width = 357;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.AutoHeight = false;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // btnThem
            // 
            this.btnThem.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnThem.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnThem.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnThem.Appearance.Options.UseBackColor = true;
            this.btnThem.Appearance.Options.UseForeColor = true;
            this.btnThem.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnThem.Location = new System.Drawing.Point(917, 17);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 30);
            this.btnThem.TabIndex = 2;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // simSA
            // 
            this.simSA.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.simSA.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.simSA.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.simSA.Appearance.Options.UseBackColor = true;
            this.simSA.Appearance.Options.UseForeColor = true;
            this.simSA.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.simSA.Location = new System.Drawing.Point(917, 52);
            this.simSA.Name = "simSA";
            this.simSA.Size = new System.Drawing.Size(75, 30);
            this.simSA.TabIndex = 3;
            this.simSA.TabStop = false;
            this.simSA.Text = "Cập Nhật";
            this.simSA.Click += new System.EventHandler(this.simSA_Click);
            // 
            // txtTuVietTat
            // 
            this.txtTuVietTat.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtTuVietTat.Location = new System.Drawing.Point(236, 5);
            this.txtTuVietTat.Name = "txtTuVietTat";
            this.txtTuVietTat.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.txtTuVietTat.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this.txtTuVietTat.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtTuVietTat.Properties.Appearance.Options.UseBackColor = true;
            this.txtTuVietTat.Properties.Appearance.Options.UseFont = true;
            this.txtTuVietTat.Properties.Appearance.Options.UseForeColor = true;
            this.txtTuVietTat.Properties.AppearanceFocused.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtTuVietTat.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtTuVietTat.Properties.AutoHeight = false;
            this.txtTuVietTat.Size = new System.Drawing.Size(165, 31);
            this.txtTuVietTat.TabIndex = 0;
            // 
            // txtViThe
            // 
            this.txtViThe.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtViThe.Location = new System.Drawing.Point(12, 39);
            this.txtViThe.Name = "txtViThe";
            this.txtViThe.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 17.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtViThe.Properties.Appearance.Options.UseFont = true;
            this.txtViThe.Size = new System.Drawing.Size(441, 156);
            this.txtViThe.TabIndex = 1;
            // 
            // labTVi
            // 
            this.labTVi.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.labTVi.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labTVi.Appearance.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labTVi.Location = new System.Drawing.Point(140, 12);
            this.labTVi.Name = "labTVi";
            this.labTVi.Size = new System.Drawing.Size(90, 19);
            this.labTVi.TabIndex = 6;
            this.labTVi.Text = "Từ Viết Tắt :";
            // 
            // labelControl1
            // 
            this.labelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.labelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Location = new System.Drawing.Point(12, 18);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(57, 19);
            this.labelControl1.TabIndex = 6;
            this.labelControl1.Text = "Vi Thể :";
            // 
            // simXA
            // 
            this.simXA.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.simXA.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.simXA.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.simXA.Appearance.Options.UseBackColor = true;
            this.simXA.Appearance.Options.UseForeColor = true;
            this.simXA.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.simXA.Location = new System.Drawing.Point(917, 87);
            this.simXA.Name = "simXA";
            this.simXA.Size = new System.Drawing.Size(75, 30);
            this.simXA.TabIndex = 7;
            this.simXA.TabStop = false;
            this.simXA.Text = "Xóa";
            this.simXA.Click += new System.EventHandler(this.simXA_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnThoat.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnThoat.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnThoat.Appearance.Options.UseBackColor = true;
            this.btnThoat.Appearance.Options.UseForeColor = true;
            this.btnThoat.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnThoat.Location = new System.Drawing.Point(917, 158);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(75, 30);
            this.btnThoat.TabIndex = 8;
            this.btnThoat.TabStop = false;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.panelControl2);
            this.panel1.Controls.Add(this.panelControl1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1004, 597);
            this.panel1.TabIndex = 9;
            // 
            // panelControl2
            // 
            this.panelControl2.Controls.Add(this.grdVietTat);
            this.panelControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl2.Location = new System.Drawing.Point(0, 201);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1004, 396);
            this.panelControl2.TabIndex = 1;
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.btnExcel);
            this.panelControl1.Controls.Add(this.btnRefet);
            this.panelControl1.Controls.Add(this.labelControl2);
            this.panelControl1.Controls.Add(this.txtKetLuan);
            this.panelControl1.Controls.Add(this.btnThoat);
            this.panelControl1.Controls.Add(this.txtTuVietTat);
            this.panelControl1.Controls.Add(this.simXA);
            this.panelControl1.Controls.Add(this.simSA);
            this.panelControl1.Controls.Add(this.labTVi);
            this.panelControl1.Controls.Add(this.btnThem);
            this.panelControl1.Controls.Add(this.labelControl1);
            this.panelControl1.Controls.Add(this.txtViThe);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1004, 201);
            this.panelControl1.TabIndex = 0;
            // 
            // btnRefet
            // 
            this.btnRefet.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRefet.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnRefet.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnRefet.Appearance.Options.UseBackColor = true;
            this.btnRefet.Appearance.Options.UseForeColor = true;
            this.btnRefet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnRefet.Location = new System.Drawing.Point(917, 123);
            this.btnRefet.Name = "btnRefet";
            this.btnRefet.Size = new System.Drawing.Size(75, 30);
            this.btnRefet.TabIndex = 11;
            this.btnRefet.TabStop = false;
            this.btnRefet.Text = "Làm mới";
            this.btnRefet.Click += new System.EventHandler(this.btnRefet_Click);
            // 
            // labelControl2
            // 
            this.labelControl2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.labelControl2.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Location = new System.Drawing.Point(470, 16);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(72, 21);
            this.labelControl2.TabIndex = 10;
            this.labelControl2.Text = "Kết luận :";
            // 
            // txtKetLuan
            // 
            this.txtKetLuan.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtKetLuan.Location = new System.Drawing.Point(470, 39);
            this.txtKetLuan.Name = "txtKetLuan";
            this.txtKetLuan.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 17.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKetLuan.Properties.Appearance.Options.UseFont = true;
            this.txtKetLuan.Size = new System.Drawing.Size(441, 156);
            this.txtKetLuan.TabIndex = 9;
            // 
            // btnExcel
            // 
            this.btnExcel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnExcel.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnExcel.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnExcel.Appearance.Options.UseBackColor = true;
            this.btnExcel.Appearance.Options.UseForeColor = true;
            this.btnExcel.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnExcel.Location = new System.Drawing.Point(836, 10);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(36, 30);
            this.btnExcel.TabIndex = 12;
            this.btnExcel.Text = "excel";
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // frm_VietTat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1004, 597);
            this.Controls.Add(this.panel1);
            this.Name = "frm_VietTat";
            this.Text = "Định nghĩa chữ viết tắt";
            this.Load += new System.EventHandler(this.frm_VietTat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdVietTat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvVietTat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTuVietTat.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtViThe.Properties)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtKetLuan.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl grdVietTat;
        private DevExpress.XtraGrid.Views.Grid.GridView gvVietTat;
        private DevExpress.XtraEditors.SimpleButton btnThem;
        private DevExpress.XtraEditors.SimpleButton simSA;
        private DevExpress.XtraEditors.TextEdit txtTuVietTat;
        private DevExpress.XtraEditors.MemoEdit txtViThe;
        private DevExpress.XtraEditors.LabelControl labTVi;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEdit1;
        private DevExpress.XtraEditors.SimpleButton simXA;
        private DevExpress.XtraEditors.SimpleButton btnThoat;
        private System.Windows.Forms.Panel panel1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.MemoEdit txtKetLuan;
        private DevExpress.XtraEditors.SimpleButton btnRefet;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
    }
}