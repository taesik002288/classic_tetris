using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClassicTetris
{
    static class Program
    {
        [STAThread] static void Main() { Application.EnableVisualStyles(); Application.Run(new Game()); }
    }

    class Game : Form
    {
        readonly Timer timer = new Timer();
        readonly Random random = new Random();
        readonly int[,] board = new int[20, 10];
        readonly int[][][] shapes = {
            new[]{new[]{0,0},new[]{1,0},new[]{2,0},new[]{3,0}},
            new[]{new[]{0,0},new[]{1,0},new[]{0,1},new[]{1,1}},
            new[]{new[]{1,0},new[]{0,1},new[]{1,1},new[]{2,1}},
            new[]{new[]{1,0},new[]{2,0},new[]{0,1},new[]{1,1}},
            new[]{new[]{0,0},new[]{1,0},new[]{1,1},new[]{2,1}},
            new[]{new[]{0,0},new[]{0,1},new[]{1,1},new[]{2,1}},
            new[]{new[]{2,0},new[]{0,1},new[]{1,1},new[]{2,1}}
        };
        readonly Color[] colors = { Color.Transparent, Color.Cyan, Color.Gold, Color.MediumPurple, Color.LimeGreen, Color.Red, Color.RoyalBlue, Color.Orange };
        int piece, next, rotation, px, py, score, lines, level = 1;
        bool paused, gameOver;

        public Game()
        {
            Text = "CLASSIC TETRIS"; ClientSize = new Size(520, 650);
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
            DoubleBuffered = true; KeyPreview = true; BackColor = Color.FromArgb(12, 14, 24);
            KeyDown += KeyPressed;
            next = random.Next(7); Spawn();
            timer.Interval = 700; timer.Tick += (s,e) => { if (!paused && !gameOver) Drop(); };
            timer.Start();
        }

        void Spawn()
        {
            piece = next; next = random.Next(7); rotation = 0; px = 3; py = 0;
            if (Collides(px, py, rotation)) gameOver = true;
            Invalidate();
        }

        Point Rotate(int x, int y, int r)
        {
            for (int i=0;i<r;i++) { int t=x; x=3-y; y=t; }
            return new Point(x,y);
        }

        bool Collides(int x, int y, int r)
        {
            foreach (int[] b in shapes[piece])
            {
                Point q=Rotate(b[0],b[1],r); int bx=x+q.X, by=y+q.Y;
                if (bx<0 || bx>=10 || by>=20 || (by>=0 && board[by,bx]!=0)) return true;
            }
            return false;
        }

        void Drop()
        {
            if (!Collides(px,py+1,rotation)) py++;
            else { Lock(); ClearLines(); Spawn(); }
            Invalidate();
        }

        void Lock()
        {
            foreach (int[] b in shapes[piece]) { Point q=Rotate(b[0],b[1],rotation); int y=py+q.Y; if(y>=0) board[y,px+q.X]=piece+1; }
        }

        void ClearLines()
        {
            int cleared=0;
            for(int y=19;y>=0;y--)
            {
                bool full=true; for(int x=0;x<10;x++) if(board[y,x]==0) full=false;
                if(!full) continue;
                cleared++;
                for(int yy=y;yy>0;yy--) for(int x=0;x<10;x++) board[yy,x]=board[yy-1,x];
                for(int x=0;x<10;x++) board[0,x]=0; y++;
            }
            if(cleared>0)
            {
                int[] points={0,100,300,500,800}; score+=points[cleared]*level; lines+=cleared;
                level=lines/10+1; timer.Interval=Math.Max(90,700-(level-1)*60);
            }
        }

        void KeyPressed(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Escape){Close();return;}
            if(e.KeyCode==Keys.P && !gameOver){paused=!paused;Invalidate();return;}
            if(e.KeyCode==Keys.R && gameOver){Array.Clear(board,0,board.Length);score=lines=0;level=1;gameOver=false;paused=false;timer.Interval=700;Spawn();return;}
            if(paused||gameOver)return;
            if((e.KeyCode==Keys.Left||e.KeyCode==Keys.A)&&!Collides(px-1,py,rotation))px--;
            if((e.KeyCode==Keys.Right||e.KeyCode==Keys.D)&&!Collides(px+1,py,rotation))px++;
            if((e.KeyCode==Keys.Up||e.KeyCode==Keys.W)) { int r=(rotation+1)%4;if(!Collides(px,py,r))rotation=r; }
            if(e.KeyCode==Keys.Down||e.KeyCode==Keys.S){Drop();score++;}
            if(e.KeyCode==Keys.Space){int d=0;while(!Collides(px,py+1,rotation)){py++;d++;}score+=d*2;Drop();}
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g=e.Graphics; g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int ox=34,oy=25,size=30;
            using(Brush well=new SolidBrush(Color.FromArgb(5,7,14)))g.FillRectangle(well,ox-4,oy-4,308,608);
            for(int y=0;y<20;y++)for(int x=0;x<10;x++)DrawCell(g,ox+x*size,oy+y*size,size,board[y,x]);
            if(!gameOver)
            {
                int ghost=py;while(!Collides(px,ghost+1,rotation))ghost++;
                foreach(int[] b in shapes[piece]){Point q=Rotate(b[0],b[1],rotation);DrawGhost(g,ox+(px+q.X)*size,oy+(ghost+q.Y)*size,size);}
                foreach(int[] b in shapes[piece]){Point q=Rotate(b[0],b[1],rotation);DrawCell(g,ox+(px+q.X)*size,oy+(py+q.Y)*size,size,piece+1);}
            }
            using(Font title=new Font("Consolas",25,FontStyle.Bold),label=new Font("Consolas",12,FontStyle.Bold),num=new Font("Consolas",18,FontStyle.Bold))
            {
                g.DrawString("TETRIS",title,Brushes.White,360,28);
                g.DrawString("SCORE",label,Brushes.Gray,365,100);g.DrawString(score.ToString("D6"),num,Brushes.White,365,125);
                g.DrawString("LINES",label,Brushes.Gray,365,180);g.DrawString(lines.ToString(),num,Brushes.White,365,205);
                g.DrawString("LEVEL",label,Brushes.Gray,365,260);g.DrawString(level.ToString(),num,Brushes.White,365,285);
                g.DrawString("NEXT",label,Brushes.Gray,365,345);
            }
            foreach(int[] b in shapes[next])DrawCell(g,365+b[0]*24,385+b[1]*24,24,next+1);
            using(Font help=new Font("맑은 고딕",9,FontStyle.Bold))
            {g.DrawString("← →  이동\n↑  회전\n↓  빠르게\nSPACE  하드 드롭\nP  일시정지\nESC  종료",help,Brushes.Silver,365,485);}
            if(paused||gameOver)
            {
                using(Brush veil=new SolidBrush(Color.FromArgb(210,0,0,0)))g.FillRectangle(veil,ox,oy,300,600);
                using(Font big=new Font("맑은 고딕",24,FontStyle.Bold),small=new Font("맑은 고딕",12,FontStyle.Bold))
                {StringFormat sf=new StringFormat{Alignment=StringAlignment.Center};g.DrawString(paused?"일시정지":"게임 오버",big,Brushes.White,new RectangleF(ox,270,300,50),sf);g.DrawString(paused?"P 키로 계속":"R 키로 다시 시작",small,Brushes.Gold,new RectangleF(ox,330,300,35),sf);}
            }
        }

        void DrawCell(Graphics g,int x,int y,int s,int value)
        {
            if(value==0){using(Pen p=new Pen(Color.FromArgb(25,255,255,255)))g.DrawRectangle(p,x,y,s,s);return;}
            Color c=colors[value];using(Brush b=new SolidBrush(c))g.FillRectangle(b,x+1,y+1,s-2,s-2);
            using(Pen hi=new Pen(Color.FromArgb(150,255,255,255),2)) { g.DrawLine(hi,x+3,y+3,x+s-4,y+3);g.DrawLine(hi,x+3,y+3,x+3,y+s-4); }
            using(Pen lo=new Pen(Color.FromArgb(120,0,0,0),2)){g.DrawLine(lo,x+s-3,y+3,x+s-3,y+s-3);g.DrawLine(lo,x+3,y+s-3,x+s-3,y+s-3);}
        }
        void DrawGhost(Graphics g,int x,int y,int s){using(Pen p=new Pen(Color.FromArgb(100,255,255,255),2))g.DrawRectangle(p,x+3,y+3,s-6,s-6);}
    }
}
