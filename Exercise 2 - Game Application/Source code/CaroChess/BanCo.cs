using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CaroChess
{
    class BanCo
    {

        private int _SoDong;
        private int _SoCot;

        public BanCo()
        {
            _SoDong = 0;
            _SoCot = 0;
        }
        public BanCo(int soDong, int soCot)
        {
            _SoDong = soDong;
            _SoCot = soCot;
        }

        public int SoDong { get => _SoDong; }
        public int SoCot { get => _SoCot; }

        public void VeBanCo(Graphics g)
        {
            for (int i = 0; i <= SoCot; i++)
            {
                g.DrawLine(QuanLyBanCo.pen, i * OCo._ChieuRong, 0, i * OCo._ChieuRong, SoDong * OCo._ChieuCao);
            }
            for (int i = 0; i <= SoDong; i++)
            {
                g.DrawLine(QuanLyBanCo.pen, 0, i * OCo._ChieuCao, SoCot * OCo._ChieuRong, i * OCo._ChieuCao);
            }
        }
        public void VeQuanCo(Graphics g, Point point, Image img, SolidBrush sb)
        {
            g.FillRectangle(sb, point.X + 1, point.Y + 1, OCo._ChieuRong - 1, OCo._ChieuCao - 1);
            g.DrawImage(img, point.X, point.Y, OCo._ChieuRong, OCo._ChieuCao);
        }
        public void XoaQuanCo(Graphics g, Point point, SolidBrush sb)
        {
            g.FillRectangle(sb, point.X + 1, point.Y + 1, OCo._ChieuRong - 1, OCo._ChieuCao - 1);
        }
    }
}
