using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public class GetThongTinSearchDTO
    {
        string _sTuNgay;
        public string STuNgay
        {
            get { return _sTuNgay; }
            set { _sTuNgay = value; }
        }

        string _sDenNgay;
        public string SDenNgay
        {
            get { return _sDenNgay; }
            set { _sDenNgay = value; }
        }

        //string _sDonViTH;
        //public string SDonViTH
        //{
        //    get { return _sDonViTH; }
        //    set { _sDonViTH = value; }
        //}

        string _sDichVu;
        public string SDichVu
        {
            get { return _sDichVu; }
            set { _sDichVu = value; }
        }

        int _bTinhTrang;
        public int BTinhTrang
        {
            get { return _bTinhTrang; }
            set { _bTinhTrang = value; }
        }
    }
}
