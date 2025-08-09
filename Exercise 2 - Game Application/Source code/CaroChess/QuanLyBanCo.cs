using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;

namespace CaroChess
{
    #region Game cờ caro
    class QuanLyBanCo
    {

        #region Properties
        private List<Player> player;
        public static Pen pen;
        public static SolidBrush sbDarkTurquoise;
        public static SolidBrush sbInitial;
        private OCo[,] _MangOCo;
        private BanCo _BanCo;
        private int _LuotDi;
        private List<OCo> list_CacNuocDaDi;
        private List<OCo> list_CacNuocUndo;
        private bool _SanSang;
        private int _CheDoChoi;

        public List<Player> Player { get => player; set => player = value; }
        public bool SanSang { get => _SanSang; }
        public int CheDoChoi { get => _CheDoChoi; set => _CheDoChoi = value; }
        public int LuotDi { get => _LuotDi; set => _LuotDi = value; }
        #endregion

        #region Initialize
        public QuanLyBanCo()
        {
            pen = new Pen(Color.Black);
            sbDarkTurquoise = new SolidBrush(Color.DarkTurquoise);
            sbInitial = new SolidBrush(Color.PaleTurquoise);
            this.Player = new List<Player>()
            {
                new Player("Player 1", Image.FromFile(Application.StartupPath+"\\Resources\\X.png")),
                new Player("Player 2", Image.FromFile(Application.StartupPath+"\\Resources\\O.png"))
            };
            _BanCo = new BanCo(22, 22);
            _MangOCo = new OCo[_BanCo.SoDong, _BanCo.SoCot];
            list_CacNuocDaDi = new List<OCo>();
            list_CacNuocUndo = new List<OCo>();
            LuotDi = 1;
        }
        #endregion

        #region Methods
        public void VeBanCo(Graphics g)
        {
            _BanCo.VeBanCo(g);
        }
        public void KhoiTaoMangOCo()
        {
            for (int i = 0; i < _BanCo.SoDong; i++)
            {
                for (int j = 0; j < _BanCo.SoCot; j++)
                {
                    _MangOCo[i, j] = new OCo(i, j, new Point(j * OCo._ChieuRong, i * OCo._ChieuCao), 0);
                }
            }
        }
        private void HuyDanhDau(Graphics g, int i)
        {
            if (list_CacNuocDaDi.Count != 0)
            {
                g.FillRectangle(sbInitial, list_CacNuocDaDi[i - 1].ViTri.X + 1, list_CacNuocDaDi[i - 1].ViTri.Y + 1,
                    OCo._ChieuRong - 1, OCo._ChieuCao - 1);
                _BanCo.VeQuanCo(g, list_CacNuocDaDi[i - 1].ViTri, Player[(i - 1) % 2].Mark, sbInitial);
            }
        }
        public bool DanhCo(int MouseX, int MouseY, Graphics g)
        {
            if (MouseX % OCo._ChieuRong == 0 || MouseY % OCo._ChieuCao == 0) return false;
            int Cot = MouseX / OCo._ChieuRong;
            int Dong = MouseY / OCo._ChieuCao;
            if (_MangOCo[Dong, Cot].SoHuu != 0) return false;

            switch (LuotDi)
            {
                case 1:
                    _MangOCo[Dong, Cot].SoHuu = 1;
                    _BanCo.VeQuanCo(g, _MangOCo[Dong, Cot].ViTri, Player[0].Mark, sbDarkTurquoise);
                    HuyDanhDau(g, list_CacNuocDaDi.Count);
                    LuotDi = 2;
                    break;
                case 2:
                    _MangOCo[Dong, Cot].SoHuu = 2;
                    _BanCo.VeQuanCo(g, _MangOCo[Dong, Cot].ViTri, Player[1].Mark, sbDarkTurquoise);
                    HuyDanhDau(g, list_CacNuocDaDi.Count);
                    LuotDi = 1;
                    break;
                default:
                    MessageBox.Show("Lỗi");
                    break;
            }
            list_CacNuocUndo = new List<OCo>();
            OCo oco = new OCo(_MangOCo[Dong, Cot].Dong, _MangOCo[Dong, Cot].Cot, _MangOCo[Dong, Cot].ViTri, _MangOCo[Dong, Cot].SoHuu);
            list_CacNuocDaDi.Add(oco);
            if (KetThucGame(Dong, Cot, _MangOCo[Dong, Cot].SoHuu))
            {
                if (list_CacNuocDaDi.Count == _BanCo.SoDong * _BanCo.SoCot)
                {
                    MessageBox.Show("Hòa!");
                }
                else
                {
                    if (CheDoChoi == 1)
                    {
                        if (_MangOCo[Dong, Cot].SoHuu == 2) MessageBox.Show("Người chơi 2 thắng!");
                        if (_MangOCo[Dong, Cot].SoHuu == 1) MessageBox.Show("Người chơi 1 thắng!");
                    }
                    if (CheDoChoi == 2)
                    {
                        if (_MangOCo[Dong, Cot].SoHuu == 2) MessageBox.Show("Người chơi 1 thắng!");
                        if (_MangOCo[Dong, Cot].SoHuu == 1) MessageBox.Show("Máy thắng!");
                    }
                }
                _SanSang = false;
                return false;
            }
            return true;
        }
        public void VeLaiQuanCo(Graphics g)
        {
            foreach (OCo oco in list_CacNuocDaDi)
            {
                if (oco.SoHuu == 1)
                    _BanCo.VeQuanCo(g, oco.ViTri, Player[0].Mark, sbInitial);
                else if (oco.SoHuu == 2)
                    _BanCo.VeQuanCo(g, oco.ViTri, Player[1].Mark, sbInitial);
            }
            if (list_CacNuocDaDi.Count > 0)
            {
                int i = list_CacNuocDaDi.Count - 1;
                _BanCo.VeQuanCo(g, list_CacNuocDaDi[i].ViTri, Player[i % 2].Mark, sbDarkTurquoise);
            }
        }
        #endregion

        #region PvP
        public void StartPvP(Graphics g)
        {
            _SanSang = true;
            list_CacNuocDaDi = new List<OCo>();
            LuotDi = 1;
            this.CheDoChoi = 1;
            KhoiTaoMangOCo();
            VeBanCo(g);
        }
        #endregion

        #region AI
        public void StartPvI(Graphics g)
        {
            _SanSang = true;
            list_CacNuocDaDi = new List<OCo>();
            LuotDi = 1;
            CheDoChoi = 2;
            KhoiTaoMangOCo();
            VeBanCo(g);
            KhoiDongAI(g);
        }
        public void KhoiDongAI(Graphics g)
        {
            if (list_CacNuocDaDi.Count == 0)
            {
                DanhCo(_BanCo.SoCot / 2 * OCo._ChieuCao + 1, _BanCo.SoDong / 2 * OCo._ChieuRong + 1, g);
            }
            else
            {
                OCo oco = TimKiemNuocDi();
                //Thread.Sleep(300);
                DanhCo(oco.ViTri.X + 1, oco.ViTri.Y + 1, g);
            }
        }
        #endregion

        #region Xử lý thắng thua
        private bool KetThucGame(int curDong, int curCot, int curSoHuu)
        {

            return DuyetNgang(curDong, curCot, curSoHuu)
                || DuyetDoc(curDong, curCot, curSoHuu)
                || DuyetCheoChinh(curDong, curCot, curSoHuu)
                || DuyetCheoPhu(curDong, curCot, curSoHuu)
                || list_CacNuocDaDi.Count == _BanCo.SoCot * _BanCo.SoCot;
        }
        private bool DuyetNgang(int curDong, int curCot, int curSoHuu)
        {
            int SoQuanDich = 0;
            int BenTrai = 0;
            for (int i = curCot - 1; i >= 0; i--)
            {
                if (_MangOCo[curDong, i].SoHuu == _MangOCo[curDong, curCot].SoHuu) BenTrai++;
                else
                {
                    if (_MangOCo[curDong, i].SoHuu != 0) SoQuanDich++;
                    break;
                }
            }
            int BenPhai = 0;
            for (int i = curCot + 1; i < _BanCo.SoCot; i++)
            {
                if (_MangOCo[curDong, i].SoHuu == _MangOCo[curDong, curCot].SoHuu) BenPhai++;
                else
                {
                    if (_MangOCo[curDong, i].SoHuu != 0) SoQuanDich++;
                    break;
                }
            }
            if (SoQuanDich == 2) return false;
            return BenTrai + BenPhai == 4;
        }
        private bool DuyetDoc(int curDong, int curCot, int curSoHuu)
        {
            int BenTren = 0;
            int SoQuanDich = 0;
            for (int i = curDong - 1; i >= 0; i--)
            {
                if (_MangOCo[i, curCot].SoHuu == _MangOCo[curDong, curCot].SoHuu) BenTren++;
                else
                {
                    if (_MangOCo[i, curCot].SoHuu != 0) SoQuanDich++;
                    break;
                }
            }
            int BenDuoi = 0;
            for (int i = curDong + 1; i < _BanCo.SoDong; i++)
            {
                if (_MangOCo[i, curCot].SoHuu == _MangOCo[curDong, curCot].SoHuu) BenDuoi++;
                else
                {
                    if (_MangOCo[i, curCot].SoHuu != 0) SoQuanDich++;
                    break;
                }
            }
            if (SoQuanDich == 2) return false;
            return BenTren + BenDuoi == 4;
        }
        private bool DuyetCheoChinh(int curDong, int curCot, int curSoHuu)
        {
            int BenTren = 0;
            int SoQuanDich = 0;
            for (int i = 1; i <= curCot; i++)
            {
                if (curDong - i < 0 || curCot - i < 0) break;
                if (_MangOCo[curDong - i, curCot - i].SoHuu == _MangOCo[curDong, curCot].SoHuu) BenTren++;
                else
                {
                    if (_MangOCo[curDong - i, curCot - i].SoHuu != 0) SoQuanDich++;
                    break;
                }
            }
            int BenDuoi = 0;
            for (int i = 1; i < _BanCo.SoDong - curDong; i++)
            {
                if (curDong + i >= _BanCo.SoDong || curCot + i >= _BanCo.SoCot) break;
                if (_MangOCo[curDong + i, curCot + i].SoHuu == _MangOCo[curDong, curCot].SoHuu) BenDuoi++;
                else
                {
                    if (_MangOCo[curDong + i, curCot + i].SoHuu != 0) SoQuanDich++;
                    break;
                }
            }
            if (SoQuanDich == 2) return false;
            return BenTren + BenDuoi == 4;
        }
        private bool DuyetCheoPhu(int curDong, int curCot, int curSoHuu)
        {
            int BenTren = 0;
            int SoQuanDich = 0;
            for (int i = 1; i <= curDong; i++)
            {
                if (curDong - i < 0 || curCot + i >= _BanCo.SoCot) break;
                if (_MangOCo[curDong - i, curCot + i].SoHuu == _MangOCo[curDong, curCot].SoHuu) BenTren++;
                else
                {
                    if (_MangOCo[curDong - i, curCot + i].SoHuu != 0) SoQuanDich++;
                    break;
                }
            }
            int BenDuoi = 0;
            for (int i = 1; i < _BanCo.SoDong - curDong; i++)
            {
                if (curDong + i >= _BanCo.SoDong || curCot - i < 0) break;
                if (_MangOCo[curDong + i, curCot - i].SoHuu == _MangOCo[curDong, curCot].SoHuu) BenDuoi++;
                else
                {
                    if (_MangOCo[curDong + i, curCot - i].SoHuu != 0) SoQuanDich++;
                    break;
                }
            }
            if (SoQuanDich == 2) return false;
            return BenTren + BenDuoi == 4;
        }
        #endregion

        #region Heuristic
        private long[] ATK = new long[] { 0, 0, 24, 52, 160, 640, 0 };
        private long[] DEF = new long[] { 0, 2, 26, 50, 150, 600, 0 };
        private OCo TimKiemNuocDi()
        {
            List<OCo> ListOptimalMove = new List<OCo>();
            OCo ocoResult = new OCo();
            long DiemMax = 0;
            for (int i = 0; i < _BanCo.SoDong; i++)
            {
                for (int j = 0; j < _BanCo.SoCot; j++)
                {
                    if (_MangOCo[i, j].SoHuu == 0)
                    {
                        long DiemTanCong = DiemTC_Doc(i, j) + DiemTC_Ngang(i, j) + DiemTC_Chinh(i, j) + DiemTC_Phu(i, j);
                        long DiemPhongNgu = DiemPN_Doc(i, j) + DiemPN_Ngang(i, j) + DiemPN_Chinh(i, j) + DiemPN_Phu(i, j);
                        _MangOCo[i, j].DiemTong = DiemTanCong > DiemPhongNgu ? DiemTanCong : DiemPhongNgu;
                        if (DiemMax < _MangOCo[i, j].DiemTong)
                        {
                            DiemMax = _MangOCo[i, j].DiemTong;
                        }
                    }
                }
            }
            for (int i = 0; i < _BanCo.SoDong; i++)
            {
                for (int j = 0; j < _BanCo.SoCot; j++)
                {
                    if (_MangOCo[i, j].DiemTong == DiemMax && _MangOCo[i, j].SoHuu == 0)
                        ListOptimalMove.Add(_MangOCo[i, j]);
                }
            }
            Random rd = new Random();
            int x = (int)rd.Next(0, ListOptimalMove.Count - 1);
            ocoResult = ListOptimalMove[x];
            return ocoResult;
        }
        #region Attack
        private long DiemTC_Doc(int curDong, int curCot)
        {
            long DiemTong = 0;
            int SoQuanTa = 0;
            int SoQuanDich = 0;
            for (int i = 1; i < 6 && curDong + i < _BanCo.SoDong; i++)
            {
                if (_MangOCo[curDong + i, curCot].SoHuu == 1)
                {
                    SoQuanTa++;
                }
                else if (_MangOCo[curDong + i, curCot].SoHuu == 2)
                {
                    SoQuanDich++;
                    break;
                }
                else break;
            }
            for (int i = 1; i < 6 && curDong - i >= 0; i++)
            {
                if (_MangOCo[curDong - i, curCot].SoHuu == 1)
                {
                    SoQuanTa++;
                }
                else if (_MangOCo[curDong - i, curCot].SoHuu == 2)
                {
                    SoQuanDich++;
                    break;
                }
                else break;
            }
            if (SoQuanDich == 2 && SoQuanTa != 0) return 0;
            if (SoQuanTa == 5) return 0;
            if (SoQuanTa == 4) DiemTong += ATK[SoQuanTa] * 5;
            else if (SoQuanTa >= 3 && SoQuanDich == 0) DiemTong += ATK[SoQuanTa] * 5;
            else DiemTong += ATK[SoQuanTa];

            return DiemTong;
        }
        private long DiemTC_Ngang(int curDong, int curCot)
        {
            long DiemTong = 0;
            int SoQuanTa = 0;
            int SoQuanDich = 0;
            for (int i = 1; i < 6 && curCot + i < _BanCo.SoCot; i++)
            {
                if (_MangOCo[curDong, curCot + i].SoHuu == 1)
                {
                    SoQuanTa++;
                }
                else if (_MangOCo[curDong, curCot + i].SoHuu == 2)
                {
                    SoQuanDich++;
                    break;
                }
                else break;
            }
            for (int i = 1; i < 6 && curCot - i >= 0; i++)
            {
                if (_MangOCo[curDong, curCot - i].SoHuu == 1)
                {
                    SoQuanTa++;
                }
                else if (_MangOCo[curDong, curCot - i].SoHuu == 2)
                {
                    SoQuanDich++;
                    break;
                }
                else break;
            }
            if (SoQuanDich == 2 && SoQuanTa != 0) return 0;
            if (SoQuanTa == 5) return 0;
            if (SoQuanTa == 4) DiemTong += ATK[SoQuanTa] * 5;
            else if (SoQuanTa >= 3 && SoQuanDich == 0) DiemTong += ATK[SoQuanTa] * 5;
            else DiemTong += ATK[SoQuanTa];

            return DiemTong;
        }
        private long DiemTC_Phu(int curDong, int curCot)
        {
            long DiemTong = 0;
            int SoQuanTa = 0;
            int SoQuanDich = 0;
            for (int i = 1; i < 6 && curCot + i < _BanCo.SoCot && curDong - i >= 0; i++)
            {
                if (_MangOCo[curDong - i, curCot + i].SoHuu == 1)
                {
                    SoQuanTa++;
                }
                else if (_MangOCo[curDong - i, curCot + i].SoHuu == 2)
                {
                    SoQuanDich++;
                    break;
                }
                else break;
            }
            for (int i = 1; i < 6 && curCot - i >= 0 && curDong + i < _BanCo.SoDong; i++)
            {
                if (_MangOCo[curDong + i, curCot - i].SoHuu == 1)
                {
                    SoQuanTa++;
                }
                else if (_MangOCo[curDong + i, curCot - i].SoHuu == 2)
                {
                    SoQuanDich++;
                    break;
                }
                else break;
            }
            if (SoQuanDich == 2 && SoQuanTa != 0) return 0;
            if (SoQuanTa == 5) return 0;
            if (SoQuanTa == 4) DiemTong += ATK[SoQuanTa] * 5;
            else if (SoQuanTa >= 3 && SoQuanDich == 0) DiemTong += ATK[SoQuanTa] * 5;
            else DiemTong += ATK[SoQuanTa];

            return DiemTong;
        }
        private long DiemTC_Chinh(int curDong, int curCot)
        {
            long DiemTong = 0;
            int SoQuanTa = 0;
            int SoQuanDich = 0;
            for (int i = 1; i < 6 && curDong + i < _BanCo.SoDong && curCot + i < _BanCo.SoCot; i++)
            {
                if (_MangOCo[curDong + i, curCot + i].SoHuu == 1)
                {
                    SoQuanTa++;
                }
                else if (_MangOCo[curDong + i, curCot + i].SoHuu == 2)
                {
                    SoQuanDich++;
                    break;
                }
                else break;
            }
            for (int i = 1; i < 6 && curDong - i >= 0 && curCot - i >= 0; i++)
            {
                if (_MangOCo[curDong - i, curCot - i].SoHuu == 1)
                {
                    SoQuanTa++;
                }
                else if (_MangOCo[curDong - i, curCot - i].SoHuu == 2)
                {
                    SoQuanDich++;
                    break;
                }
                else break;
            }
            if (SoQuanDich == 2 && SoQuanTa != 0) return 0;
            if (SoQuanTa == 5) return 0;
            if (SoQuanTa == 4) DiemTong += ATK[SoQuanTa] * 5;
            else if (SoQuanTa >= 3 && SoQuanDich == 0) DiemTong += ATK[SoQuanTa] * 5;
            else DiemTong += ATK[SoQuanTa];

            return DiemTong;
        }
        #endregion
        #region Deffense
        private long DiemPN_Doc(int curDong, int curCot)
        {
            long DiemTong = 0;
            int SoQuanTa = 0;
            int SoQuanDich = 0;
            for (int i = 1; i < 6 && curDong + i < _BanCo.SoDong; i++)
            {
                if (_MangOCo[curDong + i, curCot].SoHuu == 1)
                {
                    SoQuanTa++;
                    break;
                }
                else if (_MangOCo[curDong + i, curCot].SoHuu == 2)
                {
                    SoQuanDich++;
                }
                else break;
            }
            for (int i = 1; i < 6 && curDong - i >= 0; i++)
            {
                if (_MangOCo[curDong - i, curCot].SoHuu == 1)
                {
                    SoQuanTa++;
                    break;
                }
                else if (_MangOCo[curDong - i, curCot].SoHuu == 2)
                {
                    SoQuanDich++;
                }
                else break;
            }
            if (SoQuanTa == 2 && SoQuanDich != 0) return 0;
            if (SoQuanDich == 5) return 0;
            DiemTong -= DEF[SoQuanTa];
            if (SoQuanDich == 4) DiemTong += DEF[SoQuanDich] * 5;
            else if (SoQuanDich >= 3 && SoQuanTa == 0) DiemTong += DEF[SoQuanDich] * 5;
            else DiemTong += DEF[SoQuanDich];
            return DiemTong;
        }
        private long DiemPN_Ngang(int curDong, int curCot)
        {
            long DiemTong = 0;
            int SoQuanTa = 0;
            int SoQuanDich = 0;
            for (int i = 1; i < 6 && curCot + i < _BanCo.SoCot; i++)
            {
                if (_MangOCo[curDong, curCot + i].SoHuu == 1)
                {
                    SoQuanTa++;
                    break;
                }
                else if (_MangOCo[curDong, curCot + i].SoHuu == 2)
                {
                    SoQuanDich++;
                }
                else break;
            }
            for (int i = 1; i < 6 && curCot - i >= 0; i++)
            {
                if (_MangOCo[curDong, curCot - i].SoHuu == 1)
                {
                    SoQuanTa++;
                    break;
                }
                else if (_MangOCo[curDong, curCot - i].SoHuu == 2)
                {
                    SoQuanDich++;
                }
                else break;
            }
            if (SoQuanTa == 2 && SoQuanDich != 0) return 0;
            if (SoQuanDich == 5) return 0;
            DiemTong -= DEF[SoQuanTa];
            if (SoQuanDich == 4) DiemTong += DEF[SoQuanDich] * 5;
            else if (SoQuanDich >= 3 && SoQuanTa == 0) DiemTong += DEF[SoQuanDich] * 5;
            else DiemTong += DEF[SoQuanDich];

            return DiemTong;
        }
        private long DiemPN_Phu(int curDong, int curCot)
        {
            long DiemTong = 0;
            int SoQuanTa = 0;
            int SoQuanDich = 0;
            for (int i = 1; i < 6 && curCot + i < _BanCo.SoCot && curDong - i >= 0; i++)
            {
                if (_MangOCo[curDong - i, curCot + i].SoHuu == 1)
                {
                    SoQuanTa++;
                    break;
                }
                else if (_MangOCo[curDong - i, curCot + i].SoHuu == 2)
                {
                    SoQuanDich++;
                }
                else break;
            }
            for (int i = 1; i < 6 && curCot - i >= 0 && curDong + i < _BanCo.SoDong; i++)
            {
                if (_MangOCo[curDong + i, curCot - i].SoHuu == 1)
                {
                    SoQuanTa++;
                    break;
                }
                else if (_MangOCo[curDong + i, curCot - i].SoHuu == 2)
                {
                    SoQuanDich++;
                }
                else break;
            }
            if (SoQuanTa == 2 && SoQuanDich != 0) return 0;
            if (SoQuanDich == 5) return 0;
            DiemTong -= DEF[SoQuanTa];
            if (SoQuanDich == 4) DiemTong += DEF[SoQuanDich] * 5;
            else if (SoQuanDich >= 3 && SoQuanTa == 0) DiemTong += DEF[SoQuanDich] * 5;
            else DiemTong += DEF[SoQuanDich];

            return DiemTong;
        }
        private long DiemPN_Chinh(int curDong, int curCot)
        {
            long DiemTong = 0;
            int SoQuanTa = 0;
            int SoQuanDich = 0;
            for (int i = 1; i < 6 && curDong + i < _BanCo.SoDong && curCot + i < _BanCo.SoCot; i++)
            {
                if (_MangOCo[curDong + i, curCot + i].SoHuu == 1)
                {
                    SoQuanTa++;
                    break;
                }
                else if (_MangOCo[curDong + i, curCot + i].SoHuu == 2)
                {
                    SoQuanDich++;
                }
                else break;
            }
            for (int i = 1; i < 6 && curDong - i >= 0 && curCot - i >= 0; i++)
            {
                if (_MangOCo[curDong - i, curCot - i].SoHuu == 1)
                {
                    SoQuanTa++;
                    break;
                }
                else if (_MangOCo[curDong - i, curCot - i].SoHuu == 2)
                {
                    SoQuanDich++;
                }
                else break;
            }
            if (SoQuanTa == 2 && SoQuanDich != 0) return 0;
            if (SoQuanDich == 5) return 0;
            DiemTong -= DEF[SoQuanTa];
            if (SoQuanDich == 4) DiemTong += DEF[SoQuanDich] * 5;
            else if (SoQuanDich >= 3 && SoQuanTa == 0) DiemTong += DEF[SoQuanDich] * 5;
            else DiemTong += DEF[SoQuanDich];

            return DiemTong;
        }
        #endregion
        #endregion

        #region Undo, Redo
        public void Undo(Graphics g)
        {
            if (list_CacNuocDaDi.Count < 2 && _CheDoChoi == 2) return;
            if (list_CacNuocDaDi.Count < 1 && _CheDoChoi == 1) return;
            if (!_SanSang) return;

            OCo oCoUndo = list_CacNuocDaDi[list_CacNuocDaDi.Count - 1];
            _MangOCo[oCoUndo.Dong, oCoUndo.Cot].SoHuu = 0;
            list_CacNuocDaDi.Remove(oCoUndo);
            _BanCo.XoaQuanCo(g, oCoUndo.ViTri, sbInitial);
            list_CacNuocUndo.Add(oCoUndo);

            if (_CheDoChoi == 1)
            {
                _LuotDi = _LuotDi == 1 ? 2 : 1;
            }

            if (_CheDoChoi == 2)
            {
                OCo oCoUndo2 = list_CacNuocDaDi[list_CacNuocDaDi.Count - 1];
                _MangOCo[oCoUndo2.Dong, oCoUndo2.Cot].SoHuu = 0;
                list_CacNuocDaDi.Remove(oCoUndo2);
                _BanCo.XoaQuanCo(g, oCoUndo2.ViTri, sbInitial);
                list_CacNuocUndo.Add(oCoUndo2);
            }
            if (list_CacNuocDaDi.Count > 0)
            {
                _BanCo.VeQuanCo(g, list_CacNuocDaDi[list_CacNuocDaDi.Count - 1].ViTri, Player[_LuotDi % 2].Mark, sbDarkTurquoise);
            }
        }

        public void Redo(Graphics g)
        {
            if (list_CacNuocUndo.Count >= 2 && _CheDoChoi == 2)
            {
                _BanCo.VeQuanCo(g, list_CacNuocDaDi[list_CacNuocDaDi.Count - 1].ViTri, Player[0].Mark, sbInitial);
                OCo oCoRedo = list_CacNuocUndo[list_CacNuocUndo.Count - 1];
                _MangOCo[oCoRedo.Dong, oCoRedo.Cot].SoHuu = oCoRedo.SoHuu;
                list_CacNuocUndo.Remove(oCoRedo);
                _BanCo.VeQuanCo(g, oCoRedo.ViTri, Player[1].Mark, sbInitial);
                list_CacNuocDaDi.Add(oCoRedo);

                OCo oCoRedo2 = list_CacNuocUndo[list_CacNuocUndo.Count - 1];
                _MangOCo[oCoRedo2.Dong, oCoRedo2.Cot].SoHuu = oCoRedo2.SoHuu;
                list_CacNuocUndo.Remove(oCoRedo2);
                _BanCo.VeQuanCo(g, oCoRedo2.ViTri, Player[0].Mark, sbDarkTurquoise);
                list_CacNuocDaDi.Add(oCoRedo2);
            }
            if (_CheDoChoi == 1 && list_CacNuocUndo.Count > 0)
            {
                if (list_CacNuocDaDi.Count > 0)
                {
                    _BanCo.VeQuanCo(g, list_CacNuocDaDi[list_CacNuocDaDi.Count - 1].ViTri, Player[_LuotDi % 2].Mark, sbInitial);
                }
                OCo oCoRedo = list_CacNuocUndo[list_CacNuocUndo.Count - 1];
                _MangOCo[oCoRedo.Dong, oCoRedo.Cot].SoHuu = oCoRedo.SoHuu;
                list_CacNuocUndo.Remove(oCoRedo);
                _BanCo.VeQuanCo(g, oCoRedo.ViTri, Player[_LuotDi - 1 % 2].Mark, sbDarkTurquoise);
                list_CacNuocDaDi.Add(oCoRedo);
                _LuotDi = _LuotDi == 1 ? 2 : 1;
            }
        }
        #endregion
    }
    #endregion
}
