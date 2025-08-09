using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace CaroChess
{
    class OCo
    {
        public const int _ChieuRong = 28;
        public const int _ChieuCao = 28;

        private int _Dong;
        private int _Cot;
        private Point _ViTri;
        private int _SoHuu;
        private long _DiemTong;

        public int Dong { get => _Dong; set => _Dong = value; }
        public int Cot { get => _Cot; set => _Cot = value; }
        public Point ViTri { get => _ViTri; set => _ViTri = value; }
        public int SoHuu { get => _SoHuu; set => _SoHuu = value; }
        public long DiemTong { get => _DiemTong; set => _DiemTong = value; }

        public OCo()
        {

        }
        public OCo(int dong, int cot, Point viTri, int soHuu)
        {
            _Dong = dong;
            _Cot = cot;
            _ViTri = viTri;
            _SoHuu = soHuu;
        }
    }
}
