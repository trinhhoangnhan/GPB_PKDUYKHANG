using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public class TK_ThuLaoTH
    {
       
        public TK_ThuLaoTH()
        {
          
        }
        public TK_ThuLaoTH(string _DVCde, int _SoTien, int _SlgNgTru )
        {
            DVuCode = _DVCde;           
            SlgNgTru = _SlgNgTru;
            SoTien = _SoTien;
        }
        public 	string DVuCode{get;set;}
        public  string SoTieuBan { get; set; }
        public 	double SoTien{get;set;}
        public int DonGia { get; set; }
        public string DVChiDinh { get; set; }
        public int bKetQua { get; set; }
      
        public 	int LoaiBN{get;set;}
        public 	string SoNhapVien{get;set;}
        public 	string SoBN{get;set;}
        public 	int Lan{get;set;}
        public 	int LoaiKQ{get;set;}
        public 	string TenDVu{get;set;}
        public 	string CDate{get;set;}
        public  int Slg { get; set; }

        public int slgKQ { get; set; }
        
        public int SlgNgTru { get; set; }
        public int SlgNTru { get; set; }
        public int SlgCT { get; set; }
        public int SlgKSK { get; set; }
        public int SlgMG { get; set; }
        public int SlgTongDV { get; set; }

        public double TienNgTru { get; set; }
        public double TienNTru { get; set; }
        public double TienCT { get; set; }
        public double TienKSK { get; set; }
        public double TienMG { get; set; }

        public int TongTien { get; set; }
    }
}
