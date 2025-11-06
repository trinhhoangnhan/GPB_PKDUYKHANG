using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public class TTKetQuaPAPDTO
    {
        string _SoTBan;
        public string SoTBan
        {
            get { return _SoTBan; }
            set { _SoTBan = value; }
        }

        string _SoBN;
        public string SoBN
        {
            get { return _SoBN; }
            set { _SoBN = value; }
        }

        string _SoHS;
        public string SoHS
        {
            get { return _SoHS; }
            set { _SoHS = value; }
        }

        string _KetLuan;
        public string KetLuan
        {
            get { return _KetLuan; }
            set { _KetLuan = value; }
        }

        string _IDBacSiTH;
        public string IDBacSiTH
        {
            get { return _IDBacSiTH; }
            set { _IDBacSiTH = value; }
        }

        string _IDKTV;
        public string IDKTV
        {
            get { return _IDKTV; }
            set { _IDKTV = value; }
        }

        int _LoaiBenhPham;
        public int LoaiBenhPham
        {
            get { return _LoaiBenhPham; }
            set { _LoaiBenhPham = value; }
        }

        string _Host;
        public string Host
        {
            get { return _Host; }
            set { _Host = value; }
        }

        string _UserName;
        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
      
        DateTime _CDate;
        public DateTime CDate
        {
            get { return _CDate; }
            set { _CDate = value; }
        }
        DateTime _pDate;
        public DateTime pDate
        {
            get { return _pDate; }
            set { _pDate = value; }
        }

        string _GhiChu;
        public string GhiChu
        {
            get { return _GhiChu; }
            set { _GhiChu = value; }
        }
    }
}
