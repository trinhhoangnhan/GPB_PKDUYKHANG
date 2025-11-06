using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public class TTPhieuKSGen
    {
        string      _SoTieuBan;
        int         _ID_KQ;
        int         _IDGen;
        int         _IDChiSo;
        double      _GiaTriKS;
        double      _Tong;
        string      _TyLe;
        string      _KetLuan;

        public string KetLuan
        {
            get { return _KetLuan; }
            set { _KetLuan = value; }
        }
        
        public string TyLe
        {
            get { return _TyLe; }
            set { _TyLe = value; }
        }

        public double Tong
        {
            get { return _Tong; }
            set { _Tong = value; }
        }

        public double GiaTriKS
        {
            get { return _GiaTriKS; }
            set { _GiaTriKS = value; }
        }

        public int IDChiSo
        {
            get { return _IDChiSo; }
            set { _IDChiSo = value; }
        }

        public int IDGen
        {
          get { return _IDGen; }
          set { _IDGen = value; }
        }
       
        public int ID_KQ
        {
            get { return _ID_KQ; }
            set { _ID_KQ = value; }
        }

        public string SoTieuBan
        {
            get { return _SoTieuBan; }
            set { _SoTieuBan = value; }
        }
    }
}
