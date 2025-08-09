using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CaroChess
{
    public partial class Form1 : Form
    {
        private QuanLyBanCo caroChess;
        private Graphics grs;

        //Form cờ Caro
        public Form1()
        {
            InitializeComponent();
            caroChess = new QuanLyBanCo();
            caroChess.KhoiTaoMangOCo();
            grs = pnlBoard.CreateGraphics();
        }

        //Event vẽ bàn cờ
        private void pnlBoard_Paint(object sender, PaintEventArgs e)
        {
            caroChess.VeBanCo(grs);
            caroChess.VeLaiQuanCo(grs);
        }

        //Event click đánh cờ
        private void pnlBoard_MouseClick(object sender, MouseEventArgs e)
        {
            if (!caroChess.SanSang) return;
            if (caroChess.DanhCo(e.X, e.Y, grs))
            {
                if (caroChess.CheDoChoi == 2)
                {
                    ptbMark.BackgroundImage = caroChess.Player[1].Mark;
                    tbxName.Text = caroChess.Player[0].Name;
                    caroChess.KhoiDongAI(grs);
                }
                if (caroChess.CheDoChoi == 1)
                {
                    ptbMark.BackgroundImage = caroChess.Player[caroChess.LuotDi - 1 % 2].Mark;
                    tbxName.Text = caroChess.Player[caroChess.LuotDi - 1 % 2].Name;
                }
            }
        }

        #region Người với người
        //Event chọn chế độ chơi người với người
        private void PvP_Click(object sender, EventArgs e)
        {
            if (caroChess.SanSang == true && caroChess.CheDoChoi == 2)
            {
                if (MessageBox.Show("Bạn có chắc muốn đổi chế độ chơi?", "Thông báo", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    caroChess = new QuanLyBanCo();
                    grs.Clear(pnlBoard.BackColor);
                    caroChess.StartPvP(grs);
                    ptbMark.BackgroundImage = caroChess.Player[0].Mark;
                    tbxName.Text = caroChess.Player[0].Name;
                }
                else return;
            }
            else if (caroChess.SanSang == true && caroChess.CheDoChoi == 1)
            {
                if (MessageBox.Show("Bạn có chắc muốn chơi lại?", "Thông báo", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    caroChess = new QuanLyBanCo();
                    grs.Clear(pnlBoard.BackColor);
                    caroChess.StartPvP(grs);
                    ptbMark.BackgroundImage = caroChess.Player[0].Mark;
                    tbxName.Text = caroChess.Player[0].Name;
                }
                else return;
            }
            caroChess = new QuanLyBanCo();
            grs.Clear(pnlBoard.BackColor);
            caroChess.StartPvP(grs);
            ptbMark.BackgroundImage = caroChess.Player[0].Mark;
            tbxName.Text = caroChess.Player[0].Name;
        }

        private void pvPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /// <code>
            /// this.pvPToolStripMenuItem.Click += new System.EventHandler(this.PvP_Click);
            /// </code>
        }
        #endregion

        #region Người với máy
        //Event chọn chế độ chơi người với máy
        private void PvI_Click(object sender, EventArgs e)
        {
            if (caroChess.SanSang == true && caroChess.CheDoChoi == 1)
            {
                if (MessageBox.Show("Bạn có chắc muốn đổi chế độ chơi?", "Thông báo", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    caroChess = new QuanLyBanCo();
                    grs.Clear(pnlBoard.BackColor);
                    caroChess.StartPvP(grs);
                    ptbMark.BackgroundImage = caroChess.Player[1].Mark;
                    tbxName.Text = caroChess.Player[0].Name;
                }
                else return;
            }
            else if (caroChess.SanSang == true && caroChess.CheDoChoi == 2)
            {
                if (MessageBox.Show("Bạn có chắc muốn chơi lại?", "Thông báo", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    caroChess = new QuanLyBanCo();
                    grs.Clear(pnlBoard.BackColor);
                    caroChess.StartPvP(grs);
                    ptbMark.BackgroundImage = caroChess.Player[1].Mark;
                    tbxName.Text = caroChess.Player[0].Name;
                }
                else return;
            }
            caroChess = new QuanLyBanCo();
            grs.Clear(pnlBoard.BackColor);
            caroChess.StartPvI(grs);
            ptbMark.BackgroundImage = caroChess.Player[1].Mark;
            tbxName.Text = caroChess.Player[0].Name;
        }

        private void pvIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /// <code>
            /// this.pvIToolStripMenuItem.Click += new System.EventHandler(this.PvI_Click);
            /// </code>
        }
        #endregion

        #region Undo, Redo
        //Event Undo
        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            caroChess.Undo(grs);
            if (caroChess.CheDoChoi == 1)
            {
                ptbMark.BackgroundImage = caroChess.Player[caroChess.LuotDi - 1 % 2].Mark;
                tbxName.Text = caroChess.Player[caroChess.LuotDi - 1 % 2].Name;
            }
        }

        //Even Redo
        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            caroChess.Redo(grs);
        }
        #endregion

        #region Thoát
        //Event Exit tool strip menu (Ctrl + Q)
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Exit();
        }

        //Event close form (Alt + F4)
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Exit();
            e.Cancel = true;
        }

        //Hàm thoát
        private void Exit()
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Thông báo", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                Application.ExitThread();
            }
        }
        #endregion
    }
}
