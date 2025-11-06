using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DTO;
using System.IO;
using BUS;
using System.Data.SqlClient;
using System.Drawing.Imaging;
using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using DShowNET;
using System.Runtime.InteropServices;
using System.Collections;
using DShowNET.Device;
using DevExpress.XtraReports.UI;

namespace GPB_PKDUYKHANG
{
    public partial class frmKQTeBaoPAP : DevExpress.XtraEditors.XtraForm, ISampleGrabberCB
    {
        public frmKQTeBaoPAP()
        {
            InitializeComponent();
            initControl(this);
            ByTB = 1;
        }
        public frmKQTeBaoPAP(string ConnStr)
        {
            InitializeComponent();
            initControl(this);
            ByTB = 1;
        }

        public frmKQTeBaoPAP(TTXacNhanDTO xnf)
        {
            InitializeComponent();
            Xn = xnf;
            initControl(this);
        }

        TTXacNhanDTO _xn;
        public TTXacNhanDTO Xn
        {
            get { return _xn; }
            set { _xn = value; }
        }

        #region init_camera
        /// <summary> buffer for bitmap data. </summary>
        private byte[] savedArray;
        private bool captured = true;
        private int bufferedSize;

        /// <summary> list of installed video devices. </summary>
        private ArrayList capDevices;
        /// <summary> control interface. </summary>
        private IMediaControl mediaCtrl;
        /// <summary> capture graph builder interface. </summary>
        private ICaptureGraphBuilder2 capGraph;
        private ISampleGrabber sampGrabber;

        /// <summary> base filter of the actually used video devices. </summary>
        private IBaseFilter capFilter;

        private System.Windows.Forms.ToolBarButton toolBarBtnTune;

        /// <summary> graph builder interface. </summary>
        private IGraphBuilder graphBuilder;

        /// <summary> structure describing the bitmap to grab. </summary>
        private VideoInfoHeader videoInfoHeader;

        private const int WM_GRAPHNOTIFY = 0x00008001;	// message from graph

        private const int WS_CHILD = 0x40000000;	// attributes for video window
        private const int WS_CLIPCHILDREN = 0x02000000;
        private const int WS_CLIPSIBLINGS = 0x04000000;
        /// <summary> event when callback has finished (ISampleGrabberCB.BufferCB). </summary>
        private delegate void CaptureDone();
        /// <summary> flag to detect first Form appearance </summary>
        private bool firstActive;
#if DEBUG
        private int rotCookie = 0;

#endif
        /// <summary> start all the interfaces, graphs and preview window. </summary>
        bool StartupVideo(UCOMIMoniker mon)
        {
            int hr;
            try
            {
                if (!CreateCaptureDevice(mon))
                    return false;

                if (!GetInterfaces())
                    return false;

                if (!SetupGraph())
                    return false;

                if (!SetupVideoWindow())
                    return false;

#if DEBUG
                DsROT.AddGraphToRot(graphBuilder, out rotCookie);		// graphBuilder capGraph
#endif

                hr = mediaCtrl.Run();
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                bool hasTuner = DsUtils.ShowTunerPinDialog(capGraph, capFilter, this.Handle);
                //toolBarBtnTune.Enabled = hasTuner;

                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not start video stream\r\n" + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        /// <summary> resize preview video window to fill client area. </summary>
        void ResizeVideoWindow()
        {
            if (videoWin != null)
            {
                Rectangle rc = videoPanel.ClientRectangle;
                videoWin.SetWindowPosition(0, 0, rc.Right, rc.Bottom);
            }
        }
        /// <summary> build the capture graph for grabber. </summary>
        bool SetupGraph()
        {
            int hr;
            try
            {
                hr = capGraph.SetFiltergraph(graphBuilder);
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                hr = graphBuilder.AddFilter(capFilter, "Ds.NET Video Capture Device");
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                DsUtils.ShowCapPinDialog(capGraph, capFilter, this.Handle);

                AMMediaType media = new AMMediaType();
                media.majorType = MediaType.Video;
                media.subType = MediaSubType.RGB24;
                media.formatType = FormatType.VideoInfo;		// ???              
                hr = sampGrabber.SetMediaType(media);
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                hr = graphBuilder.AddFilter(baseGrabFlt, "Ds.NET Grabber");
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                Guid cat = PinCategory.Preview;
                Guid med = MediaType.Video;
                hr = capGraph.RenderStream(ref cat, ref med, capFilter, null, null); // baseGrabFlt 
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                cat = PinCategory.Capture;
                med = MediaType.Video;
                hr = capGraph.RenderStream(ref cat, ref med, capFilter, null, baseGrabFlt); // baseGrabFlt 
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                media = new AMMediaType();
                hr = sampGrabber.GetConnectedMediaType(media);
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);
                if ((media.formatType != FormatType.VideoInfo) || (media.formatPtr == IntPtr.Zero))
                    throw new NotSupportedException("Unknown Grabber Media Format");

                videoInfoHeader = (VideoInfoHeader)Marshal.PtrToStructure(media.formatPtr, typeof(VideoInfoHeader));
                Marshal.FreeCoTaskMem(media.formatPtr);
                media.formatPtr = IntPtr.Zero;

                hr = sampGrabber.SetBufferSamples(false);
                if (hr == 0)
                    hr = sampGrabber.SetOneShot(false);
                if (hr == 0)
                    hr = sampGrabber.SetCallback(null, 0);
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not setup graph\r\n"
                    + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        /// <summary> make the video preview window to show in videoPanel. </summary>
        bool SetupVideoWindow()
        {
            int hr;
            try
            {
                // Set the video window to be a child of the main window
                hr = videoWin.put_Owner(videoPanel.Handle);
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                // Set video window style
                hr = videoWin.put_WindowStyle(WS_CHILD | WS_CLIPCHILDREN);
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                // Use helper function to position video window in client rect of owner window
                ResizeVideoWindow();

                // Make the video window visible, now that it is properly positioned
                hr = videoWin.put_Visible(DsHlp.OATRUE);
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);

                hr = mediaEvt.SetNotifyWindow(this.Handle, WM_GRAPHNOTIFY, IntPtr.Zero);
                if (hr < 0)
                    Marshal.ThrowExceptionForHR(hr);
                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not setup video window\r\n" + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        /// <summary> create the user selected capture device. </summary>
        bool CreateCaptureDevice(UCOMIMoniker mon)
        {
            object capObj = null;
            try
            {
                Guid gbf = typeof(IBaseFilter).GUID;
                mon.BindToObject(null, null, ref gbf, out capObj);

                capFilter = (IBaseFilter)capObj;
                capObj = null;
                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not create capture device\r\n"
                    + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            finally
            {
                if (capObj != null)
                    Marshal.ReleaseComObject(capObj); capObj = null;
            }

        }

        /// <summary> video window interface. </summary>
        private IVideoWindow videoWin;

        /// <summary> event interface. </summary>
        private IMediaEventEx mediaEvt;

        /// <summary> grabber filter interface. </summary>
        private IBaseFilter baseGrabFlt;

        /// <summary> create the used COM components and get the interfaces. </summary>
        bool GetInterfaces()
        {
            Type comType = null;
            object comObj = null;
            try
            {
                comType = Type.GetTypeFromCLSID(Clsid.FilterGraph);
                if (comType == null)
                    throw new NotImplementedException(@"DirectShow FilterGraph not installed/registered!");
                comObj = Activator.CreateInstance(comType);
                graphBuilder = (IGraphBuilder)comObj; comObj = null;

                Guid clsid = Clsid.CaptureGraphBuilder2;
                Guid riid = typeof(ICaptureGraphBuilder2).GUID;
                comObj = DsBugWO.CreateDsInstance(ref clsid, ref riid);
                capGraph = (ICaptureGraphBuilder2)comObj; comObj = null;

                comType = Type.GetTypeFromCLSID(Clsid.SampleGrabber);
                if (comType == null)
                    throw new NotImplementedException(@"DirectShow SampleGrabber not installed/registered!");
                comObj = Activator.CreateInstance(comType);
                sampGrabber = (ISampleGrabber)comObj; comObj = null;

                mediaCtrl = (IMediaControl)graphBuilder;
                videoWin = (IVideoWindow)graphBuilder;
                mediaEvt = (IMediaEventEx)graphBuilder;
                baseGrabFlt = (IBaseFilter)sampGrabber;
                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not get interfaces\r\n" + ee.Message
                                , "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            finally
            {
                if (comObj != null)
                    Marshal.ReleaseComObject(comObj); comObj = null;
            }
        }

        public void InitCapDev()
        {
            if (!DsUtils.IsCorrectDirectXVersion())
            {
                MessageBox.Show(this, "DirectX 8.1 NOT installed!", "DirectShow.NET"
                                , MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close(); return;
            }

            if (!DsDev.GetDevicesOfCat(FilterCategory.VideoInputDevice, out capDevices))
            {
                MessageBox.Show(this, "No video capture devices found!", "DirectShow.NET"
                                , MessageBoxButtons.OK, MessageBoxIcon.Stop);
                //this.Close(); 
                return;
            }

            DsDevice dev = null;
            if (capDevices.Count == 1)
                dev = capDevices[0] as DsDevice;
            else
            {
                DeviceSelector selector = new DeviceSelector(capDevices);
                selector.ShowDialog(this);
                dev = selector.SelectedDevice;
            }

            if (dev == null)
            {
                this.Close();
                return;
            }

            if (!StartupVideo(dev.Mon))
            { 
                //this.Close();
                MessageBox.Show("Không kết nối camera!");
            }
        }

        /// <summary> sample callback, NOT USED. </summary>
        int ISampleGrabberCB.SampleCB(double SampleTime, IMediaSample pSample)
        {
            //Trace.WriteLine("!!CB: ISampleGrabberCB.SampleCB");
            return 0;
        }

        /// <summary> buffer callback, COULD BE FROM FOREIGN THREAD. </summary>
        int ISampleGrabberCB.BufferCB(double SampleTime, IntPtr pBuffer, int BufferLen)
        {
            if (captured || (savedArray == null))
            {
                //Trace.WriteLine("!!CB: ISampleGrabberCB.BufferCB");
                return 0;
            }

            captured = true;
            bufferedSize = BufferLen;
            //Trace.WriteLine("!!CB: ISampleGrabberCB.BufferCB  !GRAB! size = " + BufferLen.ToString());
            if ((pBuffer != IntPtr.Zero) && (BufferLen > 1000) && (BufferLen <= savedArray.Length))
                Marshal.Copy(pBuffer, savedArray, 0, BufferLen);
            //else
            //Trace.WriteLine("    !!!GRAB! failed ");
            //this.BeginInvoke(new CaptureDone(this.OnCaptureDone));
            if (p100 == 1)
            {
                this.BeginInvoke(new CaptureDone(this.OnCaptureDone));
            }
            else if (p400 == 1)
            {
                this.BeginInvoke(new CaptureDone(this.OnCaptureDonePic400));

            }
            return 0;
        }

        /// <summary> capture event, triggered by buffer callback. </summary>
        void OnCaptureDone()
        {
            try
            {
                int hr;
                if (sampGrabber == null)
                    return;
                hr = sampGrabber.SetCallback(null, 0);

                int w = videoInfoHeader.BmiHeader.Width;
                int h = videoInfoHeader.BmiHeader.Height;
                if (((w & 0x03) != 0) || (w < 32) || (w > 8196) || (h < 32) || (h > 8196))
                    return;
                int stride = w * 3;

                GCHandle handle = GCHandle.Alloc(savedArray, GCHandleType.Pinned);
                int scan0 = (int)handle.AddrOfPinnedObject();
                scan0 += (h - 1) * stride;
                Bitmap b = new Bitmap(w, h, -stride, PixelFormat.Format24bppRgb, (IntPtr)scan0);
                handle.Free();
                savedArray = null;

                Image old = pic1.Image;
                pic1.Image = b;
                if (old != null)
                    old.Dispose();
                /*======================save image====================*/
                LuuImage("\\x100_", 1);
                p100 = 0;
                /*======================end save image====================*/
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not grab picture\r\n" + ee.Message, "DirectShow.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        void OnCaptureDonePic400()
        {
            try
            {
                int hr;
                if (sampGrabber == null)
                    return;
                hr = sampGrabber.SetCallback(null, 0);

                int w = videoInfoHeader.BmiHeader.Width;
                int h = videoInfoHeader.BmiHeader.Height;
                if (((w & 0x03) != 0) || (w < 32) || (w > 8192) || (h < 32) || (h > 8192))
                    return;
                int stride = w * 3;

                GCHandle handle = GCHandle.Alloc(savedArray, GCHandleType.Pinned);
                int scan0 = (int)handle.AddrOfPinnedObject();
                scan0 += (h - 1) * stride;
                Bitmap b = new Bitmap(w, h, -stride, PixelFormat.Format24bppRgb, (IntPtr)scan0);
                handle.Free();
                savedArray = null;
                Image old = pic2.Image;
                pic2.Image = b;
                if (old != null)
                    old.Dispose();
                /*======================save image====================*/
                LuuImage("\\x400_", 2);
                p400 = 0;
                /*======================end save image====================*/
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, "Could not grab picture\r\n" + ee.Message, "DS.NET", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        /// <summary> do cleanup and release DirectShow. </summary>
        void CloseInterfaces()
        {
            int hr;
            try
            {
#if DEBUG
                if (rotCookie != 0)
                    DsROT.RemoveGraphFromRot(ref rotCookie);
#endif

                if (mediaCtrl != null)
                {
                    hr = mediaCtrl.Stop();
                    mediaCtrl = null;
                }

                if (mediaEvt != null)
                {
                    hr = mediaEvt.SetNotifyWindow(IntPtr.Zero, WM_GRAPHNOTIFY, IntPtr.Zero);
                    mediaEvt = null;
                }

                if (videoWin != null)
                {
                    hr = videoWin.put_Visible(DsHlp.OAFALSE);
                    hr = videoWin.put_Owner(IntPtr.Zero);
                    videoWin = null;
                }

                baseGrabFlt = null;
                if (sampGrabber != null)
                    Marshal.ReleaseComObject(sampGrabber);
                sampGrabber = null;

                if (capGraph != null)
                    Marshal.ReleaseComObject(capGraph);
                capGraph = null;

                if (graphBuilder != null)
                    Marshal.ReleaseComObject(graphBuilder);
                graphBuilder = null;

                if (capFilter != null)
                    Marshal.ReleaseComObject(capFilter);
                capFilter = null;

                if (capDevices != null)
                {
                    foreach (DsDevice d in capDevices)
                        d.Dispose();
                    capDevices = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH-" + ex.Message.ToString(), "Thông Báo");
            }
        }
        #endregion

        private TTKetQuaPAPDTO kqPAP = new TTKetQuaPAPDTO();

        string _sThuMucLuu;
        public string sThuMucLuu
        {
            get { return _sThuMucLuu; }
            set { _sThuMucLuu = value; }
        }
        //1: nhập kết quả theo số tiêu bản
        //0: nhâp kết quả theo cách truyền thống
        private int ByTB = 0;

        private Bitmap bmHinh1 = null;

        private Bitmap bmHinh2 = null;

        private Bitmap bmHinh3 = null;

        private Bitmap bmHinh4 = null;

        private int ketqua = 0;

        private int flagLuu = 1;

        private int flagKQ = 0;

        private int lan = 0;

        private DateTime cDate = DateTime.Today;//ngay xac nha cua ket qua

        public MemoEdit edit = new MemoEdit();
        private DataView dvVietTat = null;

        //dataTran[0]: lan ; dataTran[1]: 1=reload 0=No reload
        private int[] dataTran = new int[4];
        private static string strPathHinh = "";
        public void getPathStrHinh()
        {
            strPathHinh = "";
            DataTable dtUrl = GetThongTinSearchBUS.GetURLHinh("GPB_URLChupHinh", conpk);
            if (dtUrl != null)
            {
                strPathHinh = Convert.ToString(dtUrl.Rows[0]["GiaTri"]);
            }
        }

        public delegate void MyDelege2(object sender, Object data);
        public event MyDelege2 thoatEven;

        private int[] isImg= new int[4]{0,0,0,0};

        private void initControl(Control ctrl)
        {

            // Bỏ qua điều kiểm trừ khi nó là TextBox.
            if (ctrl.Tag == "text")
            {
                ctrl.Text = "";
            }

            // Xử lý các điều kiểm một cách đệ quy.
            // Điều này cần thiết khi có một điều kiểm chứa nhiều 
            // điều kiểm khác (ví dụ, khi bạn sử dụng Panel, 
            // GroupBox, hoặc điều kiểm container nào khác).
            foreach (Control ctrlChild in ctrl.Controls)
            {
                initControl(ctrlChild);
            }
        }

        public static string _strConnectPK;
        SqlConnection conpk;

        /// <summary>
        /// get thong tin ket noi den database phKham
        /// </summary>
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

        private void loadComboBox()
        {
            DataTable dtbs = GetThongTinSearchBUS.SearchDSBacSi(conpk);
            comBacSi.Properties.DataSource = dtbs;
            comKTV.Properties.DataSource = GetThongTinSearchBUS.SearchDSKTV(conpk);
            comDVGuiMau.Properties.DataSource = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comPTVien.Properties.DataSource = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk);
        }

        private void loadTTHC()
        {
            //set thong tin hanh chinh cua benh nha
            txtHoTen.Text = Xn.HoTen;
            int Tuoi = DateTime.Today.Year - Convert.ToInt32(Xn.NamSinh);
            txtTuoi.Text = Xn.NamSinh.ToString();
            if (Uit.it_Parse.ToBoolean(Xn.Gioi) == true)
                txtGioi.Text = "Nam";
            else
                txtGioi.Text = "Nữ";
            txtNghe.Text = Xn.DienThoai;
            txtSoHS.Text = Xn.SoHS;
            txtSoBN.Text = Xn.SoBN;
            txtDichVu.Text = Xn.TenDVu;
            txtSoNVien.Text = Xn.SoNV;
            txtDVChiDinh.Text = comDVGuiMau.Text;
            txtChuanDoan.Text = Xn.ChuanDoan;
            loadComboBox();
            txtsotieuban.Text = Xn.SoTieuBan;
            lblLoaiBN.Text = Xn.LoaiBN.ToString();
            lblDVCode.Text = Xn.DVuCode;
        }
                
        private void loadKQ()
        {          
            //load lai kq
            DataTable dt = KQBUS.GetKetQuaPAP(txtSoBN.Text, txtSoHS.Text, conpk);
            DataTable dtListBenh = GetThongTinSearchBUS.GetDsBenhPAP(conpk);
            
            if (dt.Rows.Count > 0)//da co kq
            {
                comBacSi.EditValue  = dt.Rows[0]["IDBacSiTH"].ToString();
                comKTV.EditValue    = dt.Rows[0]["IDKTV"].ToString();
                txtsotieuban.Text   = dt.Rows[0]["SoTieuBan"].ToString();
             
                //neu da co ket qua
                if (dt.Rows[0]["KetLuan"].ToString() != "")
                {                    
                    btnLuuKetQua.Enabled = false;
                    //set lai check cac loai benh
                    int IDBenhkq    = 0;
                    int IDBenh      =-1;
                    int IDNhomkq    = 0;
                    int IDNhom      =-1;
                    int idloaiBP    = 0;
                    for (int i = 0; i < dtListBenh.Rows.Count; i++)
                    {                        
                        for (int j = 0; j < dt.Rows.Count; j++)
                        {
                            idloaiBP = int.Parse(dt.Rows[j]["LoaiBenhPham"].ToString());

                            IDBenh = int.Parse(dtListBenh.Rows[i]["IDBenh"].ToString());
                            IDBenhkq = int.Parse(dt.Rows[j]["IDBenh"].ToString());

                            IDNhom = int.Parse(dtListBenh.Rows[i]["IDNhomBenh"].ToString());
                            IDNhomkq = int.Parse(dt.Rows[j]["IDNhomBenh"].ToString());
                            if ((IDBenh == IDBenhkq) && (IDNhom == IDNhomkq))
                            {
                                dtListBenh.Rows[i]["Chon"] = 1;
                            }
                        }
                    }
                    //set lai ket luan
                    txtKetLuan1.Text = "";
                    txtKetLuan1.Text = dt.Rows[0]["KetLuan"].ToString();
                  
                    radLoaiBenhPham.EditValue = idloaiBP;
                    lan = 1;
                    isImg[0] = 1;
                    Xn.KQ1 = txtsotieuban.Text;
                    //control cho truong hop da co ket qua
                    btnSuaKQ.Visible = true;
                    btnCapnhat.Visible = false;
                    btnSuaKQ.Enabled = true;
                }
                else
                {
                    for (int i = 0; i < dtListBenh.Rows.Count; i++)
                    {
                        dtListBenh.Rows[i]["Chon"] = 0;
                    }
                    txtKetLuan1.Text = "";
                    btnSuaKQ.Enabled = false;
                }
               
            }
            else//neu chua co ket qua
            {
                lan = 1;
                txtKetLuan1.Text = "";
            
                btnLuuKetQua.Enabled = true;
                btnSuaKQ.Enabled = false;

                btnCapnhat.Visible = false;
                pnlKQ.Enabled = true;
                //set so tieu ban Pyy-XXXXX
                if(ByTB != 1)
                    txtsotieuban.Text = Xn.SoTieuBan;

                for (int i = 0; i < dtListBenh.Rows.Count; i++)
                {
                    dtListBenh.Rows[i]["Chon"] = 0;
                }
            }
            gridConListBenh.DataSource = dtListBenh;
            gridVDSBenh.ExpandAllGroups();
        }
        private void processPhatHanh(bool status)
        {
            btnCapnhat.Enabled = status;
            btnLuuKetQua.Enabled = status;
            btnCapnhat.Enabled = status;
            btnSuaKQ.Enabled = status;
        }
        private void setDataToForm()
        {
            //load lai thong tin hanh chinh cua benh nhan
            loadTTHC();
            //load lai ket qua cho benh nhan
            loadKQ();           
        }
       
        private void LoadHinh(PictureEdit edit, ref Bitmap bm)
        {
            edit.Image = bm;
        }
        
        string path = "";
        private void LoadLaiHinhKQ(string lanthu, PictureEdit pic1, PictureEdit pic2
                                    , ref Bitmap Hinh1, ref Bitmap Hinh2)
        {
            string pathTemp_x100 = Application.StartupPath + "\\PictureTemp"  + "\\x100_" 
                                   + lanthu.ToString() + ".jpg";
            //x100
            if (File.Exists(pathTemp_x100))
            {
                if (!File.Exists(sThuMucLuu  + "\\x100_" + lanthu.ToString() + ".jpg"))
                {
                    File.Copy(pathTemp_x100, sThuMucLuu + "\\" 
                        + "\\x100_" + lanthu.ToString() + ".jpg");
                }
            }

            string pathHinhDaLuu_x100 = sThuMucLuu 
                + "\\x100_" + lanthu.ToString() + ".jpg";
            if (File.Exists(pathHinhDaLuu_x100))
            {
                Stream stream = File.Open(pathHinhDaLuu_x100, FileMode.Open,
                FileAccess.Read, FileShare.Delete);
                Bitmap m_Bitmap = (Bitmap)Bitmap.FromStream(stream);
                stream.Close();
                Hinh1 = m_Bitmap;
                LoadHinh(pic1, ref Hinh1);
            }
            else
            {
                Hinh1 = null;
                LoadHinh(pic1, ref Hinh1);
            }
            //x400
            string pathTemp_x400 = Application.StartupPath 
                + "\\PictureTemp"  + "\\x400_" + lanthu.ToString() + ".jpg";
            if (File.Exists(pathTemp_x400))
            {
                if (!File.Exists(sThuMucLuu + "\\x400_" + lanthu.ToString() + ".jpg"))
                {
                    File.Copy(pathTemp_x400, sThuMucLuu + 
                        "\\x400_" + lanthu.ToString() + ".jpg");
                }
            }

            string pathHinhDaLuu_x400 = sThuMucLuu + "\\x400_" + lanthu.ToString() + ".jpg";
            if (File.Exists(pathHinhDaLuu_x400))
            {
                Stream stream = File.Open(pathHinhDaLuu_x400, FileMode.Open,
                FileAccess.Read, FileShare.Delete);
                Bitmap m_Bitmap = (Bitmap)Bitmap.FromStream(stream);
                stream.Close();
                Hinh2 = m_Bitmap;
                LoadHinh(pic2, ref Hinh2);
            }
            else
            {
                Hinh2 = null;
                LoadHinh(pic2, ref Hinh2);
            }
        }
        
        private void LoadHinh()
        {
            //load lai hinh kq
            LoadLaiHinhKQ(txtsotieuban.Text, pic1, pic2, ref bmHinh1, ref bmHinh2);
        }

        public string DVuCode = "";
        private string pathTemp = "";
        public string sThuGoc = "";
        
        double br = 0;
        double ct = 0;
        Bitmap img;
        //void finalFrame_NewFrame(object sender, NewFrameEventArgs eventArgs)
        //{
        //    img = (Bitmap)eventArgs.Frame.Clone();
        //    pictureBox1.Image = img;

        //    img = null;
        //}
        internal class ConnInfo
        {
            public string error_code { get; set; }
            public string error_msg { get; set; }
            public string result { get; set; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="func"></param>
        /// <param name="listParam"></param>
        /// <returns></returns>
        public String makeLoginParam(String func, params String[] listParam)
        {
            String strParam = "{\"func\":\"" + func + "\",\"uuid\":\"\",\"params\":[";
            if (listParam.Length > 0)
            {
                for (int i = 0; i < listParam.Length - 1; i++)
                {
                    strParam += "\"" + listParam[i] + "\",";
                }
                strParam += "\"" + listParam[listParam.Length - 1] + "\"";
            }
            strParam += "]}";

            return strParam;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uuid"></param>
        /// <param name="classname"></param>
        /// <param name="func"></param>
        /// <param name="listParam"></param>
        /// <returns></returns>
        public String makeRegisterParam(string uuid, string classname
                                        , string func, params String[] listParam)
        {
            String strParam = "{\"class\":\"" + classname + "\","
                            + "\"func\":\"" + func + "\","
                            + "\"uuid\":\"" + uuid + "\",\"params\":[";
            if (listParam.Length > 0)
            {
                for (int i = 0; i < listParam.Length - 1; i++)
                {
                    strParam += "\"" + listParam[i] + "\",";
                }
                strParam += "\"" + listParam[listParam.Length - 1] + "\"";
            }
            strParam += "]}";

            return strParam;
        }

        public string urlLogin = "";
        public string urlService = "";
        private void frmKetQua_Load(object sender, EventArgs e)
        {
            try
            {
                //urlLogin = "https://dakhoabuudien.vncare.vn/vnpthis/RestService";
                //urlService = "https://dakhoabuudien.vncare.vn/vnpthis/AjaxService";
                radLoaiBenhPham.EditValue = 1;
                txtdosang.Text = "0";
                CnPKham();
                getPathStrHinh();
                CreateDir();
                if (ByTB != 1)
                {
                    setDataToForm();
                    ptnByTB.Visible = false;
                    txtsotieuban.Enabled = false;
                }
                loadComboBox();
                LoadHinh();

                if (txtKetLuan1.Text != "")
                    flagKQ = 1;
                btngo_Click(sender, e);

                dvVietTat = VietTatBUS.GetVietTatAll(conpk).DefaultView;
                dvVietTat.Sort = "ChuTat";


                ///***++++++++++++++++++++++++++++++++++++++++++++++*/
                ////phan của chuc nang chup hinh//
              
                /***++++++++++++++++++++++++++++++++++++++++++++++*/
                if (firstActive)
                    return;
                firstActive = true;
                InitCapDev();
                ///***++++++++++++++++++++++++++++++++++++++++++++++*/
                ////thông tin kết nối API
                ////1.	Đăng nhập
                //uriString = urlLogin;
                //string reqData = makeLoginParam("doLogin"
                //                                , new String[] { "{?=call prc_login(?2S,?3S)}"
                //                                                , "BVBDHCM.GPB"
                //                                                , hensu.Pass_API });
                //string responseValue = "";
                //int error_code = -1;
                //ConnInfo resultReq = null;
                //do
                //{
                //    responseValue = sendRequest(reqData);
                //    resultReq = JsonConvert.DeserializeObject<ConnInfo>(responseValue);
                //    error_code = Uit.it_Parse.ToInteger(resultReq.error_code);
                //} while (error_code != 0);
                //JObject rss = JObject.Parse(resultReq.result);
                //UUID = (string)rss["UUID"];

                ////Đăng ký sử dụng LISSvc
                //uriString = urlService;
                //reqData = makeRegisterParam(UUID, "AjaxSvc", "register", new String[] { "LISSvc" });
                //responseValue = sendRequest(reqData);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }            
        } 

        void frm_thoatEven(object sender, object data)
        {
            LoadHinh();
            isImg = (int[])data;
        }

        private void btnChupHinh_Click(object sender, EventArgs e)
        {
            try
            {
                frmChupHinh_AF frmHinh = new frmChupHinh_AF(txtsotieuban.Text, 0);
                //frmHinh.sThuMucLuu = this.sThuMucLuu;
                frmHinh.thoatEven += new frmChupHinh_AF.DelegeChupH(frm_thoatEven);
                frmHinh.sophieu = Xn.SoBN;

                frmHinh.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        /// <summary>
        /// clear hinh tren picbox
        /// </summary>
        /// <param name="NumHinh">1: hinh 1; 2: hinh; 0: all</param>
        private void ClearHinh(int NumHinh)
        {
            if (NumHinh == 1)
            {
                if (bmHinh1 != null)
                {
                    bmHinh1.Dispose();
                    bmHinh1 = null;
                    pic1.Image = null;
                    pic1.Refresh();
                }
            }
            else if (NumHinh == 2)
            {
                if (bmHinh2 != null)
                {
                    bmHinh2.Dispose();
                    bmHinh2 = null;
                    pic2.Image = null;
                    pic2.Refresh();
                }
            }
            else if (NumHinh == 0)
            {
                if (bmHinh1 != null)
                {
                    bmHinh1.Dispose();
                    bmHinh1 = null;
                    pic1.Image = null;
                    pic1.Refresh();
                }
                if (bmHinh2 != null)
                {
                    bmHinh2.Dispose();
                    bmHinh2 = null;
                    pic2.Image = null;
                    pic2.Refresh();
                }
            }
        }

        private void ClearHinh(ref PictureEdit pic, ref Bitmap hinh)
        {
            if (hinh != null)
            {
                hinh.Dispose();
                hinh = null;
                pic.Image = null;
                pic.Refresh();                
            }            
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            try
            {
                if (flagKQ == 0)
                {
                    DialogResult result = MessageBox.Show("Bạn Chưa lưu kết quả./n" +
                        " Bạn có muốn lưu kết quả không ?", "Thông báo", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        btnLuuKetQua_Click(sender, e);
                    }
                }
                ClearHinh(ref pic1,ref bmHinh1);
                ClearHinh(ref pic2, ref bmHinh2);
                CloseInterfaces();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }          
        }

        private void CreateDir()
        {
            string goc = strPathHinh;
            DateTime dt;
            if (Xn != null)
                dt = Uit.it_Parse.ToDateTime( Xn.NgayNhan);
            else
                dt = DateTime.Today;
            string namthang = dt.Year.ToString() + Uit.it_String.Right("0" + dt.Month.ToString(), 2);
            if (!Directory.Exists(goc + "\\" + namthang.Substring(0, 4)))
            {
                Directory.CreateDirectory(goc + "\\" + namthang.Substring(0, 4));
            }
            if (!Directory.Exists(goc + "\\" + namthang.Substring(0, 4) + "\\" + namthang.Substring(2, 4)))
            {
                Directory.CreateDirectory(goc + "\\" + namthang.Substring(0, 4) + "\\" + namthang.Substring(2, 4));
            }
            this.sThuMucLuu = goc + "\\" + namthang.Substring(0, 4) + "\\" + namthang.Substring(2, 4);
        }

        private bool CheckSave()
        {               
            if (txtKetLuan1.Text.Trim() == "")
            {
                ErrorProvider.SetError(txtKetLuan1, "Bạn phải nhập kết luận!");
                return false;
            }
            else
                ErrorProvider.ClearErrors();
            return true;
        }

        internal class ResInfo
        {
            public string error_code { get; set; }
            public string error_msg { get; set; }
            public string ngay { get; set; }
            public string result { get; set; }
        }

        private void btnLuuKetQua_Click(object sender, EventArgs e)
        {
            try
            {
                if (CheckSave())
                {
                    this.ketqua = 1;
                    ///kiem tra ket qua truoc khi luu
                    ///set value ket qua                
                    kqPAP.SoBN          = txtSoBN.Text;
                    kqPAP.SoHS          = txtSoHS.Text;
                    kqPAP.SoTBan        = txtsotieuban.Text;
                    kqPAP.KetLuan       = txtKetLuan1.Text;
                    kqPAP.IDBacSiTH     = comBacSi.EditValue.ToString();
                    kqPAP.IDKTV         = comKTV.EditValue.ToString();
                    kqPAP.LoaiBenhPham  = int.Parse(radLoaiBenhPham.EditValue.ToString());

                    kqPAP.Host      = Uit.it_Computer.ComputerName().ToString();
                    kqPAP.UserName  = "";
                    kqPAP.CDate     = DateTime.Today;
                    kqPAP.pDate     = DateTime.Now;
             
                    Boolean rs = false;      
             
                    DataTable dtkq = new DataTable();
                    dtkq = (DataTable)gridConListBenh.DataSource;
                    DataTable dtChanges = dtkq.GetChanges(DataRowState.Modified);
                    if (dtChanges == null)
                    {
                        MessageBox.Show("Bạn phải chọn kết quả", "Thông báo");
                        return;
                    }
                    //insert master
                    rs = KQBUS.InsertKetQuaPAP(kqPAP, conpk); 
                    if (rs)
                    {
                        rs = false;
                        //insert detail
                        if (dtChanges != null)
                        {
                            int IDBenh =0;
                            int IDNhom =0;
                            for (int i = 0; i < dtChanges.Rows.Count; i++)
                            {
                                if (int.Parse(dtChanges.Rows[i]["Chon"].ToString())==1)
                                {
                                    IDBenh = int.Parse(dtChanges.Rows[i]["IDBenh"].ToString());
                                    IDNhom = int.Parse(dtChanges.Rows[i]["IDNhomBenh"].ToString());
                                    KQBUS.InsertKetQuaPAP_dtl(kqPAP.SoTBan, IDBenh, IDNhom, conpk);
                                }
                            }
                        }
                        //apdate vao table xac nhan                     
                        rs = KQBUS.UpdateXacNhan(kqPAP.SoBN, kqPAP.SoTBan, 1, hensu.DACOKQ, conpk);
                        
                        if (rs)
                        {
                            dataTran[0] = lan;
                            if (lan >= 1)
                                dataTran[1] = 1;
                        }
                        btnLuuKetQua.Enabled = false;
                        btnSuaKQ.Enabled = true;
                        pnlKQ.Enabled = false;
                                              
                        flagLuu = 1;
                        flagKQ = 1;
                        ////update status to his
                        //ResInfo rsUpda = updTrangThaiBN(2);
                        //lblMess.Text = rsUpda.error_code.ToString();
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }           
        }

        //public string uriString = "";
        //string UUID = "";
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="trangthai"></param>
        ///// <returns></returns>
        //ResInfo updTrangThaiBN(int trangthai)
        //{
        //    string responseValue = "";
        //    ResInfo resultReq = null;
        //    string reqData = "";
        //    //Danh mục khoa phòng chỉ định
        //    uriString = urlService;
        //    reqData = makeUpdParam(UUID, "LISSvc", "LISGP_Update_Result"
        //                            , txtKetLuan1.Text
        //                            , trangthai
        //                            , txtSoBN.Text
        //                            , lblNgayChiDinh.Text
        //                            , new String[] {
        //                                            lblDVCode.Text,     //maxn
        //                                            txtKetLuan1.Text,   //ketqua
        //                                            "",                 //ketquahtml
        //                                            txtKetLuan1.Text,   //ketluan
        //                                            "",                 //ghichu
        //                                            DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
        //                                            "CT.1.79023.000111",//mamay
        //                                            comBacSi.EditValue.ToString(),//mabacsithuchien
        //                                            comBacSi.Text,      //bacsithuchien
        //                                            });
        //    responseValue = sendRequest(reqData);
        //    resultReq = JsonConvert.DeserializeObject<ResInfo>(responseValue);
        //    return resultReq;
        //}
        
        //public CookieContainer cookie = new CookieContainer();
        //public string sendRequest(string reqData)
        //{
        //    HttpWebRequest request = null;
        //    HttpWebResponse response = null;
        //    if (uriString != null)
        //    {
        //        if (!String.IsNullOrEmpty(reqData))
        //        {
        //            request = (HttpWebRequest)WebRequest.Create(uriString);
        //            request.CookieContainer = cookie;
        //            request.Method = "POST";
        //            request.ContentLength = 0;
        //            request.ContentType = "Text/plain; charset=utf-8";
        //            var encoding = new UTF8Encoding();
        //            var bytes = Encoding.GetEncoding("UTF-8").GetBytes(reqData);
        //            request.ContentLength = bytes.Length;
        //            request.ServerCertificateValidationCallback
        //                = delegate (object sender, X509Certificate certificate
        //                            , X509Chain chain, SslPolicyErrors sslPolicyErrors)
        //                {
        //                    return true;
        //                };
        //            request.ServicePoint.Expect100Continue = false;
        //            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //            using (var writeStream = request.GetRequestStream())
        //            {
        //                writeStream.Write(bytes, 0, bytes.Length);
        //            }
        //        }

        //        using (response = (HttpWebResponse)request.GetResponse())
        //        {
        //            var responseValue = String.Empty;

        //            if (response.StatusCode != HttpStatusCode.OK)
        //            {
        //                var message = String.Format("Request failed. Received HTTP {0}", response.StatusCode); throw new ApplicationException(message);
        //            }

        //            // grab the response 
        //            using (var responseStream = response.GetResponseStream())
        //            {
        //                if (responseStream != null)
        //                    using (var reader = new StreamReader(responseStream))
        //                    {
        //                        responseValue = reader.ReadToEnd();
        //                    }
        //            }
        //            return responseValue;
        //        }
        //    }
        //    else
        //    {
        //        Console.Write("-----------Loi ket noi kiem tra lai endpoint---------");
        //    }
        //    return null;
        //}

        //public String makeUpdParam(string uuid, string classname,
        //                            string func, string Resutl, int Status,
        //                            string Sophieu, string ngayThang, params String[] listParam)
        //{
        //    String strParam = "{"
        //                    + "\"class\": \"" + classname + "\","
        //                    + "\"func\": \"" + func + "\","
        //                    + "\"uuid\": \"" + uuid + "\","
        //                    + "\"params\": ["
        //                    + "\"" + Sophieu + "\","
        //                    + "\"" + ngayThang + "\",[{";//ngay chi dinh
        //    if (listParam.Length > 0)
        //    {
        //        strParam += "\"maxn\": \"" + listParam[0] + "\",";
        //        strParam += "\"ketqua\": \"" + listParam[1] + "\",";
        //        strParam += "\"ketquahtml\": \"" + listParam[2] + "\",";
        //        strParam += "\"ketluan\": \"" + listParam[3] + "\",";
        //        strParam += "\"ghichu\": \"" + listParam[4] + "\",";
        //        strParam += "\"thoigiantra\": \"" + listParam[5] + "\",";
        //        strParam += "\"mamay\": \"" + listParam[6] + "\",";
        //        strParam += "\"mabacsithuchien\": \"" + listParam[7] + "\",";
        //        strParam += "\"bacsithuchien\": \"" + listParam[8] + "\",";
        //        strParam += "\"tgthuchien\": \"" + listParam[5] + "\",";
        //        strParam += "\"mabsduyet\": \"" + listParam[7] + "\",";
        //        strParam += "\"bsduyet\": \"" + listParam[8] + "\"";
        //    }
        //    strParam += "}]," +
        //        "\"" + Resutl + "\"," +
        //        "\"" + Status + "\"" +
        //        "]" +
        //        "}";

        //    return strParam;
        //}

        private void btnInKQ_Click(object sender, EventArgs e)
        {
            try
            {
                if (flagKQ == 0)
                {
                    XtraMessageBox.Show("Chưa có kết quả!", "Thông báo");
                }
                else if (flagLuu == 1)
                {
                    rptKQPAP rptKQ = new rptKQPAP();
                    SerDataToReport(rptKQ);
                    rptKQ.Print();
                    //UpdatePhatHanh(1);
                }
                else
                {
                    XtraMessageBox.Show("Chưa lưu kết quả!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void checkKQ(rptKQPAP rptKQ, DataTable dt)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                int loaiBP = int.Parse(dt.Rows[i]["LoaiBenhPham"].ToString());
                int IDNhomBenh = int.Parse(dt.Rows[i]["IDNhomBenh"].ToString());
                int IDBenh = int.Parse(dt.Rows[i]["IDBenh"].ToString());
                if (loaiBP == 1)
                {
                    rptKQ.chknhungdich.Checked = true;
                }
                else
                {
                    rptKQ.chkthuongquy.Checked = true;
                }
                switch (IDNhomBenh)
                {
                    case 5:
                        switch (IDBenh)
                        {
                            case 2:
                                rptKQ.txt12.Checked = true;
                                break;
                            case 3:
                                rptKQ.txt13.Checked = true;
                                break;
                            case 4:
                                rptKQ.txt14.Checked = true;
                                break;
                            case 5:
                                rptKQ.txt15.Checked = true;
                                break;
                            case 6:
                                rptKQ.txt16.Checked = true;
                                break;
                            case 28:
                                rptKQ.txt28.Checked = true;
                                break;
                        }
                        break;
                    case 2:
                        switch (IDBenh)
                        {
                            case 7:
                                rptKQ.txt27.Checked = true;
                                break;
                            case 8:
                                rptKQ.txt210.Checked = true;
                                break;
                            case 9:
                                rptKQ.txt211.Checked = true;
                                break;
                            case 10:
                                rptKQ.txt212.Checked = true;
                                break;
                            case 11:
                                rptKQ.txt213.Checked = true;
                                break;
                            case 12:
                                rptKQ.txt214.Checked = true;
                                break;
                        }
                        break;
                    case 3:
                        switch (IDBenh)
                        {
                            case 18:
                                rptKQ.txt318.Checked = true;
                                break;
                            case 23:
                                rptKQ.txt323.Checked = true;
                                break;
                            case 24:
                                rptKQ.txt324.Checked = true;
                                break;
                            case 25:
                                rptKQ.txt325.Checked = true;
                                break;
                            case 26:
                                rptKQ.txt326.Checked = true;
                                break;
                            case 27:
                                rptKQ.txt327.Checked = true;
                                break;

                        }
                        break;
                    case 4:
                        switch (IDBenh)
                        {
                            case 13:
                                rptKQ.txt415.Checked = true;
                                break;
                            case 14:
                                rptKQ.txt416.Checked = true;
                                break;
                            case 15:
                                rptKQ.txt417.Checked = true;
                                break;
                            case 16:
                                rptKQ.txt418.Checked = true;
                                break;
                            case 17:
                                rptKQ.txt419.Checked = true;
                                break;
                            case 29:
                                rptKQ.txt31.Checked = true;
                                break;
                            case 30:
                                rptKQ.txt420.Checked = true;
                                break;
                            case 31:
                                rptKQ.txt421.Checked = true;
                                break;

                        }
                        break;

                }
            }
        }

        private int SerDataToReport(rptKQPAP rptKQ)
        {
            DateTime cdate = DateTime.Today, cdate2 = DateTime.Today;
            DataTable dt = KQBUS.GetKetQuaPAP(txtSoBN.Text,txtSoHS.Text, conpk);
            DataTable dtUrl = GetThongTinSearchBUS.GetURLHinh("GPB_LieHe", conpk);
            if (dtUrl != null)
            {
                rptKQ.lblphanhoi.Text = Convert.ToString(dtUrl.Rows[0]["GiaTri"]);
            }

            DataTable dtGBP_BieuNgu = GetThongTinSearchBUS.GetURLHinh("GBP_BieuNgu", conpk);
            if (dtGBP_BieuNgu != null)
            {
                rptKQ.lblBenhVien.Text = Convert.ToString(dtGBP_BieuNgu.Rows[0]["GiaTri"]);
            }

            DataTable dtGPB_Khoa = GetThongTinSearchBUS.GetURLHinh("GPB_Khoa", conpk);
            if (dtGPB_Khoa != null)
            {
                rptKQ.lblKhoa.Text = Convert.ToString(dtGPB_Khoa.Rows[0]["GiaTri"]);
            }

            DataTable dtGPB_DiaChi = GetThongTinSearchBUS.GetURLHinh("GPB_DiaChi", conpk);
            if (dtGPB_DiaChi != null)
            {
                rptKQ.lblDCBenhVien.Text = Convert.ToString(dtGPB_DiaChi.Rows[0]["GiaTri"]);
            }

            rptKQ.picLogo.Image = new Bitmap(Application.StartupPath + "//images//logo.png");

            if (chkKoHeader.CheckState == CheckState.Checked)
            {
                rptKQ.picLogo.Visible = false;
                rptKQ.lblDCBenhVien.Visible = false;
                rptKQ.lblBenhVien.Visible = false;
                rptKQ.lblphanhoi.Visible = false;
                //rptKQ.picChungChi.Visible = false;
            }
            else
            {
                rptKQ.picLogo.Visible = true;
                rptKQ.lblDCBenhVien.Visible = true;
                rptKQ.lblBenhVien.Visible = true;
                rptKQ.lblphanhoi.Visible = true;
                //rptKQ.picChungChi.Visible = true;
            }

            if (dt.Rows.Count > 0)
            { 
                rptKQ.txtSoTieuBan.Text = dt.Rows[0]["SoTieuBan"].ToString().ToUpper();
               // rptKQ.barSoTieuBan.Text = dt.Rows[0]["SoTieuBan"].ToString().ToUpper();
                rptKQ.txtDiaChi.Text = dt.Rows[0]["DiaChi"].ToString();
                rptKQ.txtketluan.Text = dt.Rows[0]["KetLuan"].ToString();
                rptKQ.txtbslaymau.Text = comPTVien.Text.ToString();
                rptKQ.txtDViChiDinh.Text = comDVGuiMau.Text.ToString();
                //rptKQ.picLogo.Image = new Bitmap(Application.StartupPath + "//images//logo.png");
                checkKQ(rptKQ, dt);
            }
            else
            {
                return 1;
            }

            string gioi = "";
            if (Uit.it_Parse.ToBoolean(Xn.Gioi))
                gioi = "Nam";
            else
                gioi = "Nữ";

            //rptKQ.barSoHS.Text = txtSoHS.Text;
            //rptKQ.txtSoBN.Text = txtSoBN.Text;

            rptKQ.txthoten.Text = Xn.HoTen.ToUpper();
            rptKQ.txtGioiTinh.Text = gioi;

            rptKQ.txttuoi.Text = dt.Rows[0]["NamSinh"].ToString()
                                        + "(" + dt.Rows[0]["Tuoi"].ToString() + " Tuổi)";
            rptKQ.txtchuandoan.Text = Xn.ChuanDoan;
            rptKQ.txtngaylaymau.Text = Uit.it_Parse.ToDateTime(Xn.NgayLayMau).ToString("dd/MM/yyyy");

            rptKQ.txtngaynhanmau.Text = Uit.it_Parse.ToDateTime(Xn.NgayNhan).ToString("dd/MM/yyyy");

            if (txtKetLuan1.Text == "")
            {
                return 1;
            }

            rptKQ.piclan1.Image = pic1.Image;
            rptKQ.piclan2.Image = pic2.Image;
            cdate = DateTime.Parse(dt.Rows[0]["CDate"].ToString());
            rptKQ.txttendv.Text = "Đơn Vị:";

            rptKQ.txtngaythang.Text = "Ngày " + cdate.Day.ToString("00") +
                                  " Tháng " + cdate.Month.ToString("00") +
                                  " Năm " + cdate.Year.ToString("0000");

            if (rptKQ.piclan1.Image == null)
            {
                rptKQ.piclan1.Visible = false;
            }
            if (rptKQ.piclan2.Image == null)
            {
                rptKQ.piclan2.Visible = false;
            }
            rptKQ.txtngaygioin.Text = DateTime.Now.ToString("dd/MM/yyyy, HH:mm:ss");
            rptKQ.txtbsthuchien.Text = comBacSi.Text;
           
            return 0;
        }

        private void btnPrintRevew_Click(object sender, EventArgs e)
        {
            try
            {
                if (flagKQ != 0 && flagLuu != 0)
                {
                    rptKQPAP rptKQ = new rptKQPAP();
                    int rs = SerDataToReport(rptKQ);
                    if (rs != 0)
                    {
                        MessageBox.Show("Bạn chưa nhập kết luận!", "Thông Báo");
                        return;
                    }
                    rptKQ.ShowPreviewDialog();
                    //UpdatePhatHanh(1);
                }
                else
                {
                    DevExpress.LookAndFeel.UserLookAndFeel lookAndFeel = new DevExpress.LookAndFeel.UserLookAndFeel(this);
                    XtraMessageBox.Show(lookAndFeel, "Chưa lưu kết quả.\nBạn phải lưu kết quả trước");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void frmKetQua_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (thoatEven != null)
            {
                thoatEven(this, dataTran);
            }
            CloseInterfaces();
            
        }
               
        /// <summary>
        /// xoa hinh kho xoa ket qua
        /// </summary>
        /// <param name="kqLan">hinh ket qua lan thu i</param>
        /// <param name="loaiHinh">loai hinh x100 hay x400</param>
        private void xoaHinh(ref PictureEdit picXoa, ref Bitmap hinhXoa
                            , string kqLan, string loaiHinh)
        {
            string urlServer = sThuMucLuu +"\\" + loaiHinh + "_" + kqLan + ".jpg";
            string urlLocal = Application.StartupPath + "\\PictureTemp"
                                   + "\\" + loaiHinh + "_" + kqLan + ".jpg";
            if (File.Exists(urlServer))
            {
                //clear hinh
                ClearHinh(ref picXoa, ref hinhXoa); 
                //xoa hinh
                File.Delete(urlServer);
            }
            if (File.Exists(urlLocal))
            {
                //clear hinh
                ClearHinh(ref picXoa, ref hinhXoa);
                //xoa hinh
                File.Delete(urlLocal);
            }
        }

        private void btnXoaKQ_Click(object sender, EventArgs e)
        {
            try
            {
                //xoa database
                bool rs = KQBUS.DeleteKQPAP(txtSoBN.Text, conpk);

                if (rs)
                {
                    //xoa hinh
                    //xoaHinh(ref picCL1, ref bmHinh1, txtsotieuban.Text, "X100");
                    //xoaHinh(ref picCL2, ref bmHinh2, txtsotieuban.Text, "X400");
                    //xoa detail
                    bool rsdel = false;
                    rsdel = KQBUS.DeleteKQPAP_dtl(txtSoBN.Text, conpk);

                    //update xac nhan
                    bool kqup = false;
                    kqup = KQBUS.UpdateXacNhan(txtSoBN.Text,txtsotieuban.Text, 0, 1, conpk);
                    if (kqup)
                    {
                        //dataTran[0]: lan ; dataTran[1]: 1=reload 0=No reload
                        dataTran[0] = 0;
                        dataTran[1] = 1;
                        flagLuu = 0;
                        flagKQ = 0;
                        btngo_Click(sender, e);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void btnSuaKQ_Click(object sender, EventArgs e)
        {
            try
            {
                flagLuu = 0;
                pnlKQ.Enabled = true;
                btnLuuKetQua.Enabled = false;
                btnSuaKQ.Visible = false;
                btnCapnhat.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (CheckSave())
                {
                    kqPAP.SoBN = txtSoBN.Text;
                    kqPAP.KetLuan = txtKetLuan1.Text;
                    kqPAP.IDBacSiTH = comBacSi.EditValue.ToString();
                    kqPAP.IDKTV = comKTV.EditValue.ToString();
                    kqPAP.LoaiBenhPham = int.Parse(radLoaiBenhPham.EditValue.ToString());

                    kqPAP.Host = Uit.it_Computer.ComputerName().ToString();
                    kqPAP.UserName ="";
                    kqPAP.CDate = DateTime.Today;
                    kqPAP.pDate = DateTime.Now;
          
                    //kiem tra cho ke qua nao khong
                    DataTable dtListBenh = GetThongTinSearchBUS.GetDsBenhPAP(conpk);//ds cac benh
                    
                    //kiem tra luoi kq
                    DataTable dtkq = new DataTable();
                    dtkq = (DataTable)gridConListBenh.DataSource;
                    DataTable dtChanges = dtkq.GetChanges(DataRowState.Modified);
                    DataTable dtUnChanges = dtkq.GetChanges(DataRowState.Unchanged);
                    int numUncheck = 0;
                    for (int i = 0; i < dtChanges.Rows.Count; i++)
                    {
                        if (int.Parse(dtChanges.Rows[i]["Chon"].ToString()) == 0)
                        {
                            numUncheck++;
                        }
                    }
                    if (dtListBenh.Rows.Count == (dtUnChanges.Rows.Count + numUncheck))
                    {
                        MessageBox.Show("Bạn phải chon kế quả bệnh!!!", "Thông Báo");
                        frmKetQua_Load(sender, e);
                        btnCapnhat.Visible = false;
                        btnSuaKQ.Visible = true;
                        return;
                    }
                    else//update master
                    {
                        bool rsUpMas = false;
                        rsUpMas = KQBUS.UpdateKetQuaPAP(kqPAP, conpk);
                        //update status to his
                       // ResInfo rsUpda = updTrangThaiBN(2);
                        //lblMess.Text = rsUpda.error_code.ToString();
                        //if (rsUpMas == false)
                        //{
                        //    MessageBox.Show("Cập nhật thất bại!!", "Thông Báo");
                        //    return;
                        //}
                    }
                    //cap nhat cac ket qua detail
                    bool rsdel = false;
                    rsdel = KQBUS.DeleteKQPAP_dtl(txtsotieuban.Text, conpk);
                    if (rsdel)
                    {                        
                        if (dtChanges != null)
                        {
                            bool rsins = true;
                            for (int i = 0; i < dtChanges.Rows.Count; i++)
                            {
                                if (int.Parse(dtChanges.Rows[i]["Chon"].ToString()) == 1)
                                {
                                    int IDBenh =int.Parse(dtChanges.Rows[i]["IDBenh"].ToString());
                                    int IDNhomBenh =int.Parse(dtChanges.Rows[i]["IDNhomBenh"].ToString());
                                    rsins &= KQBUS.InsertKetQuaPAP_dtl(txtsotieuban.Text, IDBenh
                                                                        , IDNhomBenh, conpk);
                                }
                            }
                            if (rsins)
                            { 
                                btnSuaKQ.Visible = true;
                                btnCapnhat.Visible = false;
                                pnlKQ.Enabled = false;
                                flagLuu = 1;
                                flagKQ = 1;
                            }
                           
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void frmKetQua_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    if (btnCapnhat.Enabled == true)
                        btnCapnhat_Click(sender, e);
                    break;
                case Keys.F3:
                    if (btnSuaKQ.Enabled == true)
                        btnSuaKQ_Click(sender, e);
                    break;
                case Keys.F4:
                    if (btnLuuKetQua.Enabled == true)
                    {
                        btnLuuKetQua_Click(sender, e);
                    }
                    
                    break;
                case Keys.F8:
                    btnInKQ_Click(sender, e);
                    break;
                case Keys.F9:
                    btnChupHinhX100_Click(sender, e);
                    break;
                case Keys.F10:
                    btnChupHinhX400_Click(sender, e);
                    break;               
                case Keys.F12:
                    if (!txtsotieuban.Text.Trim().Equals(""))
                    {
                        btnNext_Click(sender, e);
                        SendKeys.Send("{TAB}");
                    }
                    break;
                case Keys.F11:
                    if (!txtsotieuban.Text.Trim().Equals("") && btnPrevious.Enabled == true)
                        btnPrevious_Click(sender, e);
                    break;
            }    
        }

        private void btnXoaH1_Click(object sender, EventArgs e)
        {
            try
            {
                xoaHinh(ref pic1, ref bmHinh1, txtsotieuban.Text, "X100");
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH- " + ex.Message, "Thông Báo");
            }
        }

        private void btnXoaH2_Click(object sender, EventArgs e)
        {
            try
            {
                xoaHinh(ref pic2, ref bmHinh2, txtsotieuban.Text, "X400");
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH- " + ex.Message, "Thông Báo");
            }
        }

        private void txtKetLuan1_Leave(object sender, EventArgs e)
        {
            this.txtKetLuan1.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.txtKetLuan1.Properties.Appearance.Options.UseBackColor = true;
        }

        private void txtKetLuan1_Enter(object sender, EventArgs e)
        {
            this.txtKetLuan1.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(211)))));
            this.txtKetLuan1.Properties.Appearance.Options.UseBackColor = true;
        }
        
        /// <summary>
        /// Lay chuoi tu phai sang theo leng truyen vao
        /// </summary>
        /// <param name="value">chuoi can cat</param>
        /// <param name="length">chieu dai can cat</param>
        /// <returns>chuoi can cat</returns>
        public string Right(string value, int length)
        {
            return value.Substring(value.Length - length);
        }

        /// <summary>
        /// hàm lấy chuỗi từ trái sang
        /// </summary>
        /// <param name="value">giá trị của chuỗi cần cắt</param>
        /// <param name="length">chiều dài cảu chuỗi con</param>
        /// <returns>cuỗi cần lấy</returns>
        public string Left(string value, int length)
        {
            return value.Substring(0, length);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            int numCur = 0, numPrev = 0;
            string pre = "";
            if (txtsotieuban.Text.ToUpper() == "P__-_____")
            {
                return;
            }
            else
            {
                numCur = int.Parse(Right(txtsotieuban.Text, hensu.LengTeBao));
            }
            
            if (numCur <= 2)
                btnPrevious.Enabled = false;
            numPrev = numCur - 1;
            pre = Left(txtsotieuban.Text.ToUpper(), 4);
            txtsotieuban.Text = pre + numPrev.ToString("00000");

            btngo_Click(sender, e);         
        }

        private void btngo_Click(object sender, EventArgs e)
        {
            string SoTieuBan = txtsotieuban.Text;
            if (SoTieuBan.Equals(""))
                return;
            Xn = new TTXacNhanDTO();
            DataTable dt = GetThongTinSearchBUS.SearchDaXacNhanBySoTB(SoTieuBan, conpk);
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    btnChupHinhX100.Enabled = true;
                    btnChupHinhX400.Enabled = true;

                    txtSoHS.Text = dt.Rows[0]["SoHS"].ToString();
                    Xn.SoHS = txtSoHS.Text;
                    txtSoBN.Text = dt.Rows[0]["SoBN"].ToString();
                    Xn.SoBN = dt.Rows[0]["SoBN"].ToString();
                    txtSoNVien.Text = dt.Rows[0]["sonhapvien"].ToString();
                    Xn.SoNV = dt.Rows[0]["sonhapvien"].ToString();
                    txtHoTen.Text = dt.Rows[0]["HoTen"].ToString();
                    Xn.HoTen = dt.Rows[0]["HoTen"].ToString();
                    txtGioi.Text = dt.Rows[0]["gioi"].ToString();
                    Xn.Gioi = dt.Rows[0]["GioiTinh"].ToString();
                    txtTuoi.Text = dt.Rows[0]["namsinh"].ToString()
                                 + "(" + dt.Rows[0]["tuoi"].ToString() + " Tuổi)";
                    Xn.NamSinh = dt.Rows[0]["namsinh"].ToString();
                    Xn.Tuoi = dt.Rows[0]["tuoi"].ToString();

                    txtDichVu.Text = dt.Rows[0]["tendvu"].ToString();
                    Xn.TenDVu = dt.Rows[0]["tendvu"].ToString();

                    txtNghe.Text = dt.Rows[0]["DienThoai"].ToString();
                    Xn.Nghe = dt.Rows[0]["Nghe"].ToString();   

                    txtChuanDoan.Text = dt.Rows[0]["chandoan"].ToString();
                    Xn.ChuanDoan = dt.Rows[0]["chandoan"].ToString();

                    Xn.NgayLayMau = dt.Rows[0]["ngaylaymau"].ToString();
                    Xn.NgayNhan = dt.Rows[0]["ngaynhan"].ToString();
                    Xn.DVuCode = dt.Rows[0]["dvucode"].ToString();

                    comDVGuiMau.EditValue = dt.Rows[0]["IDDViGuiMau"].ToString();
                    comPTVien.EditValue = dt.Rows[0]["ptvid"].ToString();

                    lblDVCode.Text = Xn.DVuCode;
                    lblLoaiBN.Text = dt.Rows[0]["LoaiBN"].ToString();
                    lblNgayChiDinh.Text = Uit.it_Parse.ToDateTime( dt.Rows[0]["NgayChiDInh"]).ToString("dd/MM/yyyy");
                    CreateDir();
                    flagKQ = 1;
                    flagLuu = 1;
                    ReloadImage(pathTemp, sThuMucLuu);
                    //tao folder tam tren local de luu hinh
                    string[] words = txtSoBN.Text.Split(new string[] { "*" }, StringSplitOptions.None);
                    string stb = "";
                    if (words.Length > 1)
                        stb = words[0] + "_" + words[1];
                    else
                        stb = txtSoBN.Text;
                    pathTemp = Application.StartupPath + "\\PictureTemp";

                    if (!Directory.Exists(pathTemp))
                    {
                        Directory.CreateDirectory(pathTemp);
                    }
                }
                else
                {
                    initControl(this);                   
                }
            }
            
            LoadHinh();

            loadKQ();
        }

        private void LoadHinh(PictureEdit edit, string pathStr)
        {
            if (File.Exists(pathStr))
            {
                if (edit.Name == "pic1")
                {
                    Stream stream = File.Open(pathStr, FileMode.Open,
                    FileAccess.Read, FileShare.Delete);
                    bmHinh1 = (Bitmap)Bitmap.FromStream(stream);
                    stream.Close();
                    edit.Image = bmHinh1;
                }

                if (edit.Name == "pic2")
                {
                    Stream stream = File.Open(pathStr, FileMode.Open,
                    FileAccess.Read, FileShare.Delete);
                    bmHinh2 = (Bitmap)Bitmap.FromStream(stream);
                    stream.Close();
                    edit.Image = bmHinh2;
                }
            }

        }

        private void LoadHinh_FromURL(PictureEdit edit, string pathStr)
        {
            if (File.Exists(pathStr))
            {
                if (edit.Name == "pic100")
                {
                    Stream stream = File.Open(pathStr, FileMode.Open,
                    FileAccess.Read, FileShare.Delete);
                    bmHinh1 = (Bitmap)Bitmap.FromStream(stream);
                    stream.Close();
                    edit.Image = bmHinh1;
                }

                if (edit.Name == "pic400")
                {
                    Stream stream = File.Open(pathStr, FileMode.Open,
                    FileAccess.Read, FileShare.Delete);
                    bmHinh2 = (Bitmap)Bitmap.FromStream(stream);
                    stream.Close();
                    edit.Image = bmHinh2;
                }
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="urlTemp">url tren may local</param>
        /// <param name="urlSer">url tren may server</param>
        public void ReloadImage(string urlTemp, string urlSer)
        {
            //load hinh x100
            string urlLocal1 = "";
            string urlServ1 = "";
            string[] words = txtSoBN.Text.Split(new string[] { "*" }, StringSplitOptions.None);
            string sobn = "";

            if (words.Length > 1)
                sobn = words[0] + "_" + words[1];
            else
                sobn = txtSoBN.Text;
            DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(DVuCode, conpk);
            int NhomPL = 0;
            if (dtPL.Rows.Count > 0)
                NhomPL = int.Parse(dtPL.Rows[0]["IDLoai"].ToString());
          
            urlLocal1 = urlTemp + "x100_" + txtsotieuban.Text + ".jpg";
            urlServ1 = urlSer + "x100_" + txtsotieuban.Text + ".jpg";
           
            if (File.Exists(urlLocal1))
            {
                LoadHinh_FromURL(pic1, urlLocal1);
            }
            else if (File.Exists(urlServ1))
            {
                LoadHinh_FromURL(pic1, urlServ1);
            }
            else
            {
                ClearHinh(1);
                if (pic1.Name == "pic100")
                {
                    bmHinh1 = null;
                    pic1.Image = null;
                }
            }

            //load hinh x400
            string urlLocal2 = "";
            string urlServ2 = "";

            urlLocal2 = urlTemp + "x400_" + txtsotieuban.Text + ".jpg";
            urlServ2 = urlSer + "\\x400_" + txtsotieuban.Text + ".jpg";
          
            if (File.Exists(urlLocal2))//neu co hinh o local thi load o local 
            {
                LoadHinh_FromURL(pic2, urlLocal2);
            }
            else if (File.Exists(urlServ2))//neu co hinh o server thi load o local
            {
                LoadHinh_FromURL(pic2, urlServ2);
            }
            else
            {
                ClearHinh(2);
                if (pic2.Name == "pic400")
                {
                    bmHinh2 = null;
                    pic2.Image = null;
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int numCur = 0, numNext = 0;
            string pre = "";
            if (txtsotieuban.Text.ToUpper() == "P__-_____")
            {
                return;
            }
            else
            {
                numCur = int.Parse(Right(txtsotieuban.Text, hensu.LengTeBao));
            }
            
            if (numCur >= 1)
                btnPrevious.Enabled = true;
            numNext = numCur + 1;
           
            pre = Left(txtsotieuban.Text.ToUpper(), 4);
            txtsotieuban.Text = pre + numNext.ToString("00000");
           
            btngo_Click(sender, e);
            
        }

        private void txtsotieuban_Validated(object sender, EventArgs e)
        {
            btngo_Click(sender, e);
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            dvVietTat = VietTatBUS.GetVietTatAll( conpk).DefaultView;
            dvVietTat.Sort = "ChuTat";
        }

        public void LookUpAndReplace(ref MemoEdit textBox)
        {

            textBox.AutoSizeInLayoutControl = true;

            string originalText, resultText, tempText;
            int head, tail;
            tail = textBox.SelectionStart - 2;
            head = tail;
            originalText = textBox.Text;
            while (head >= 0 && originalText.Substring(head, 1) != " " && originalText.Substring(head, 1) != "\n") head--;
            head++;
            if (tail >= head)
            {
                tempText = originalText.Substring(head, tail - head + 1);
                int id = dvVietTat.Find(tempText);
                if (id >= 0)
                {
                    string replaceText = "";
                   
                    if(dvVietTat[id]["NoiDung2_uni"].ToString().Trim()!="")
                        replaceText = dvVietTat[id]["NoiDung2_uni"].ToString().ToUpper();
                    else
                        replaceText = dvVietTat[id]["NoiDung1_uni"].ToString();

                    resultText = originalText.Substring(0, head) + replaceText + originalText.Substring(tail + 1);
                    textBox.Text = resultText;
                    textBox.SelectionStart = tail + 2 + replaceText.Length - tempText.Length;
                    edit.ScrollToCaret();
                }
            }
        }

        public string TuVietTat(string text, int vt)
        {
            try
            {
                text = text.Substring(0, vt);
                if (text.Length > 0)
                {
                    string[] a = text.Split(' ', '\n');
                    string word = a[a.Length - 1];

                    return word;
                }
                else
                    return "";
            }
            catch
            {
                return "";
            }
        }

        private void txtKetLuan1_KeyUp(object sender, KeyEventArgs e)
        {
            edit = sender as MemoEdit;
            if (e.Control)
                return;
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Space:
                        {
                            string text = edit.Text;
                            int vt = edit.SelectionStart - 1;
                            if (text.TrimEnd().Length >= 2)
                            {
                                string tutat = TuVietTat(text, vt);
                                if (tutat.Length >= 2)
                                {
                                    LookUpAndReplace(ref edit);
                                }
                            }
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không gõ tắt được!");
            }
        }

        private void UpdatePhatHanh(int TinhTrang)
        {
            string SoTieuBan = txtsotieuban.Text.ToUpper();
            bool ok = false;

            string sp = "UPDATE dbo.GPB_KQBENHPAP           \n"
                    + "SET 						            \n"
                    + " isPhatHanh = " + TinhTrang + "	\n"
                    + "WHERE 					            \n"
                    + "	SoTieuBan	= '" + SoTieuBan + "'	\n";

            ok = Uit.it_SQL.ExecuteNonQuery(sp);
        }

        private void btnChupHinhX400_Click(object sender, EventArgs e)
        {
            try
            {
                /*=====================================*/
                int hr;
                p400 = 1;
                if (savedArray == null)
                {
                    int size = videoInfoHeader.BmiHeader.ImageSize;
                    if ((size < 1000) || (size > 16000000))
                        return;
                    savedArray = new byte[size + 64000];
                }

                Image old = pic2.Image;
                pic2.Image = null;
                if (old != null)
                    old.Dispose();

                captured = false;
                hr = sampGrabber.SetCallback(this, 1);
                /*=====================================*/
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH" + ex.Message.ToString(), "Thông Báo");
                return;
            }
        }
        private int p100 = 0, p400 = 0;
        private void btnChupHinhX100_Click(object sender, EventArgs e)
        {
            try
            {
                /*=====================================*/
                int hr;
                p100 = 1;
                if (savedArray == null)
                {
                    int size = videoInfoHeader.BmiHeader.ImageSize;
                    if ((size < 1000) || (size > 16000000))
                        return;
                    savedArray = new byte[size + 64000];
                }

                Image old = pic1.Image;
                pic1.Image = null;
                if (old != null)
                    old.Dispose();
                captured = false;
                hr = sampGrabber.SetCallback(this, 1);
                /*=====================================*/
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH" + ex.Message.ToString(), "Thông Báo");
                return;
            }


        }

        /// <summary>
        /// crop image to new size
        /// </summary>
        /// <param name="img">bitmap to crop</param>
        /// <param name="cropArea"> rectangle crop</param>
        /// <returns></returns>
        private static Image cropImage(Bitmap img, Rectangle cropArea)
        {
            Bitmap bmpImage = new Bitmap(img);
            return bmpImage.Clone(cropArea, bmpImage.PixelFormat);
        }

        private void ChinhDoSang(string pathStrbf, string pathStr)
        {
            Bitmap m_Bitmap;
            if (txtdosang.Text == "")
                txtdosang.Text = "0";
            float value = float.Parse(txtdosang.Text) * 5;
            if (value != 0)
            {
                //doc file
                Stream stream = File.Open(pathStrbf, FileMode.Open,
                                        FileAccess.ReadWrite, FileShare.Delete);
                m_Bitmap = (Bitmap)Bitmap.FromStream(stream);
                stream.Close();

                BitmapFilter.Brightness(m_Bitmap, value);//tang do sang 
                BitmapFilter.Contrast(m_Bitmap, (sbyte)value);//tang do net

                ///crop image
                Rectangle cropRect = new Rectangle(10, 3, m_Bitmap.Width - 20, m_Bitmap.Height - 4);
                Bitmap target = new Bitmap(m_Bitmap);
                target = (Bitmap)cropImage(m_Bitmap, cropRect);

                target.Save(pathStr, ImageFormat.Jpeg);//save file moi chup thanh file moi 
                File.Delete(pathStrbf);//xoa file goc di
            }
            else
            {
                //doc file
                Stream stream = File.Open(pathStrbf, FileMode.Open,
                    FileAccess.ReadWrite, FileShare.Delete);
                m_Bitmap = (Bitmap)Bitmap.FromStream(stream);
                stream.Close();
                Bitmap target = new Bitmap(m_Bitmap);
                target.Save(pathStr, ImageFormat.Jpeg);
            }
        }

        private void btnXoatKQ_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(" Bạn có muốn xóa kết quả không ?", 
                "Thông báo", MessageBoxButtons.YesNo,
                       MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                //xóa kết quả
                KQBUS.DeleteKQPAP(txtsotieuban.Text, conpk);

                //update table xac nhan
                KQBUS.UpdateXacNhan(txtSoBN.Text, txtsotieuban.Text, 3, hensu.CHUAKQ, conpk);

                //update lên his
                //ResInfo rsUpda = updTXoaKQ_GPBBN(1);
                MessageBox.Show("đã xóa xong!");
                btngo_Click(sender, e);
            }
        }

        //ResInfo updTXoaKQ_GPBBN(int trangthai)
        //{
        //    string responseValue = "";
        //    ResInfo resultReq = null;
        //    string reqData = "";
        //    //Danh mục khoa phòng chỉ định
        //    uriString = urlService;
        //    reqData = makeUpdParam(UUID, "LISSvc", "LISGP_Update_Result"
        //                            , string.Empty
        //                            , trangthai
        //                            , txtSoBN.Text
        //                            , string.Empty
        //                            , new String[] {
        //                                            lblDVCode.Text, //maxn
        //                                            string.Empty, //ketqua
        //                                            string.Empty, //ketquahtml
        //                                            string.Empty, //ketluan
        //                                            string.Empty, //ghichu
        //                                            DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
        //                                            string.Empty,//mamay
        //                                            string.Empty,//mabacsithuchien
        //                                            string.Empty, //bacsithuchien
        //                                            });
        //    responseValue = sendRequest(reqData);
        //    resultReq = JsonConvert.DeserializeObject<ResInfo>(responseValue);
        //    return resultReq;
        //}

        private void pic1_DoubleClick(object sender, EventArgs e)
        {
            btnChupHinhX100_Click(sender, e);
        }

        private void pic2_DoubleClick(object sender, EventArgs e)
        {
            btnChupHinhX400_Click(sender, e);
        }

        private void LuuImage(string PreName, int imgTimes)
        {
            string sotieuban = txtsotieuban.Text;
            string[] words = txtSoBN.Text.Split(new string[] { "*" }, StringSplitOptions.None);
            string sobn = "";
            if (words.Length > 1)
                sobn = words[0] + "_" + words[1];
            else
                sobn = txtSoBN.Text;

            string ThuMucLuu = sThuMucLuu;

            string pathHinh1Ser = "";
            string pathStr = "";
            string pathStrbF = "";//Hinh truoc chinh sua

            DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(DVuCode, conpk);
            int NhomPL = 0;
            if (dtPL.Rows.Count > 0)
                NhomPL = int.Parse(dtPL.Rows[0]["IDLoai"].ToString());

            pathStr = pathTemp + PreName + sotieuban + ".jpg";
            pathStrbF = pathTemp + PreName + sotieuban + "bf_" + ".jpg";
            pathHinh1Ser = ThuMucLuu + PreName + sotieuban + ".jpg";
            
            //save image to temp directory
            if (imgTimes == 1)
            {
                if (pic1.Image != null)
                {
                    pic1.Image.Save(pathStrbF, ImageFormat.Jpeg);
                    ChinhDoSang(pathStrbF, pathStr);
                    LoadHinh(pic1, pathStr); ;
                }
            }
            if (imgTimes == 2)
            {
                if (pic2.Image != null)
                {
                    pic2.Image.Save(pathStrbF, ImageFormat.Jpeg);
                    ChinhDoSang(pathStrbF, pathStr);
                    pic2.Image = null;
                    LoadHinh(pic2, pathStr);
                }
            }

            if (File.Exists(pathStr))
            {             
                isImg[0] = 1;
                /// if not exists directory then create directory
                if (!Directory.Exists(ThuMucLuu))
                {
                    Directory.CreateDirectory(ThuMucLuu);
                }
                ///delete if exists
                if (File.Exists(pathHinh1Ser))
                {
                    File.Delete(pathHinh1Ser);
                }
                //copy hinh to server
                File.Copy(pathStr, pathHinh1Ser);

                ///delete file local
                File.Delete(pathStr);
            }
        }

    }
}