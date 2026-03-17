using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static MonstersAttack.Globals;
using System.Runtime.InteropServices;

namespace MonstersAttack
{
    
    public partial class MonstersAttack : Form
    {
        
        [DllImport("winmm.dll")]
        private static extern long mciSendString(
                                                string command,
                                                StringBuilder returnValue,
                                                int returnLength,
                                                IntPtr winHandle);
        private Form form;
        private Image player = Image.FromFile("player.jpg");
        private Image zombie = Image.FromFile("zombie.jpg");
        private Image skeleton = Image.FromFile("skeleton.jpg");
        private Image spider = Image.FromFile("spider.jpg");
        private int cnt, totCnt, maxCnt, musicTime;
        private bool canAdd;
        
        List<Monster> monsters;
        
        private int time;
        
        public MonstersAttack()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        
        public void MonstersAttack_Load(object sender, EventArgs e)
        {

            MessageBox.Show("W,A,S,D,E -> Up,Left,Down,Right,Attack");
            
            form = this;

            this.BackColor = Color.Aqua;

            this.CreateGraphics().Clear(Color.Aqua);

            Player.Life = 20;

            Player.Score = 0;

            scoreLbl.Text = "Score : 0";

            life.Value = 100;

            timer1.Enabled = true;

            monsters = new List<Monster>();
            
            time = 0;

            cnt = 0;

            totCnt = 0;

            maxCnt = 10;

            musicTime = 0;

            canAdd= true;

            Random rn = new Random();

            Player.X = rn.Next(0, this.Width - 55);
            Player.Y = rn.Next(30, this.Height - 100);

            this.Update();
            this.Invalidate();
            this.Refresh();

            mciSendString("play music.wav", null, 0, IntPtr.Zero);

        }

        private void MonstersAttack_Paint(object sender, PaintEventArgs e)
        {
            
            if (Player.Life > 0)
            {

                e.Graphics.DrawImage(player, Player.X, Player.Y);

            }
            
            foreach (Monster m in monsters)
            {

                if (m.Life > 0)
                {

                    Image temp;

                    if (m is Zombie)
                    {

                        temp = zombie;

                    }
                    else if (m is Skeleton)
                    {

                        temp = skeleton;

                    }
                    else
                    {

                        temp = spider;

                    }

                    e.Graphics.DrawImage(temp, m.X, m.Y);

                }

            }

            if (maxCnt == 20)
            {

                e.Graphics.FillEllipse(new SolidBrush(Color.White), 500, 50, 30, 30);

            }

        }

        private void MonstersAttack_KeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyData == Keys.W)
            {

                Player.Y = Math.Max(30, Player.Y - 10);

                form.Update();
                form.Invalidate();
                form.Refresh();

            }
            else if (e.KeyData == Keys.A)
            {

                Player.X = Math.Max(0, Player.X - 10);

                form.Update();
                form.Invalidate();
                form.Refresh();

            }
            else if (e.KeyData == Keys.S)
            {

                Player.Y = Math.Min(form.Height - 100, Player.Y + 10);

                form.Update();
                form.Invalidate();
                form.Refresh();

            }
            else if (e.KeyData == Keys.D)
            {

                Player.X = Math.Min(form.Width - 55, Player.X + 10);

                form.Update();
                form.Invalidate();
                form.Refresh();

            }
            else if (e.KeyData == Keys.E)
            {

                foreach (Monster m in monsters)
                {

                    if (m.Life > 0)
                    {

                        string temp, tmp;

                        if (m is Zombie)
                        {

                            temp = "zombiehurt.wav";
                            tmp = "zombiedeath.wav";

                        }
                        else if (m is Skeleton)
                        {

                            temp = "skeletonhurt.wav";
                            tmp = "skeletondeath.wav";

                        }
                        else
                        {

                            temp = "spidersound.wav";
                            tmp = "spiderdeath.wav";

                        }

                        if (Math.Abs(Player.X - m.X) <= 10
                            && Math.Abs(Player.Y - m.Y) <= 10)
                        {

                            canAdd = false;

                            m.Life = Math.Max(0, m.Life - (m.Defense - Player.Attack));

                            if (m.Life > 0)
                            {

                                mciSendString("play " + temp, null, 0, IntPtr.Zero);

                            }
                            else
                            {

                                mciSendString("play " + tmp, null, 0, IntPtr.Zero);

                            }
                            
                        }
                        else
                        {

                            canAdd= true;

                        }

                        if (m.Life == 0)
                        {
                            
                            cnt--;

                            Player.Score += m.Points;

                            scoreLbl.Text = "Score : " + Player.Score;

                            form.Update();
                            form.Invalidate();
                            form.Refresh();

                        }

                    }

                }

            }

        }
        
        private void timer1_Tick(object sender, EventArgs e)
        {
            
            time++;

            if (canAdd)
            {

                musicTime++;

            }
            
            if (musicTime > 116)
            {
                
                musicTime = 0;

                mciSendString("close music.wav", null, 0, IntPtr.Zero);

                mciSendString("play music.wav", null, 0, IntPtr.Zero);

            }

            if (time % 10 == 0)
            {

                Player.Life = Math.Min(20, Player.Life + 1);

                life.Value = Player.Life * 100 / 20;

            }
            
            if (cnt < maxCnt && totCnt < 70)
            {

                Random rn = new Random();

                int prob = rn.Next(0, 101);

                if (prob <= 15)
                {

                    totCnt++;

                    cnt++;

                    int x = rn.Next(0, form.Width - 55);
                    int y = rn.Next(30, form.Height - 100);

                    monsters.Add(new Zombie(x, y));

                    form.Update();
                    form.Invalidate();
                    form.Refresh();

                }
                else if (prob <= 25)
                {

                    totCnt++;

                    cnt++;

                    int x = rn.Next(0, form.Width - 55);
                    int y = rn.Next(30, form.Height - 100);

                    monsters.Add(new Skeleton(x, y));

                    form.Update();
                    form.Invalidate();
                    form.Refresh();

                }
                else if (prob <= 30)
                {

                    totCnt++;

                    cnt++;

                    int x = rn.Next(0, form.Width - 55);
                    int y = rn.Next(30, form.Height - 100);

                    monsters.Add(new Spider(x, y));

                    form.Update();
                    form.Invalidate();
                    form.Refresh();

                }

            }
            
            foreach (Monster m in monsters)
            {

                if (m.Life > 0)
                {

                    string temp;

                    if (m is Zombie)
                    {

                        temp = "zombiesound.wav";

                    }
                    else if (m is Skeleton)
                    {

                        temp = null;

                    }
                    else
                    {

                        temp = "spidersound.wav";

                    }

                    Random rn = new Random();

                    int prob = rn.Next(0, 10);

                    if (prob >= 0 && prob <= 2)
                    {

                        if (temp != null)
                        {

                            canAdd = false;

                            mciSendString("play " + temp, null, 0, IntPtr.Zero);

                        }
                        else
                        {

                            canAdd = true;

                        }

                    }
                    else
                    {

                        canAdd = true;

                    }

                    if (Math.Abs(Player.X - m.X) > 10
                        || Math.Abs(Player.Y - m.Y) > 10)
                    {

                        m.AttackTime = -1;

                        int dx = 0, dy = 0;

                        if (Player.X != m.X)
                        {

                            dx = (Math.Abs(Player.X - m.X) / (Player.X - m.X)) * m.MoveSpeed;

                        }

                        if (Player.Y != m.Y)
                        {

                            dy = (Math.Abs(Player.Y - m.Y) / (Player.Y - m.Y)) * m.MoveSpeed;

                        }

                        m.X = Math.Max(0, Math.Min(form.Width - 55, m.X + dx));
                        m.Y = Math.Max(30, Math.Min(form.Height - 100, m.Y + dy));

                        form.Update();
                        form.Invalidate();
                        form.Refresh();

                    }
                    else
                    {

                        if (m.AttackTime == -1)
                        {

                            m.AttackTime = time;

                        }

                        if (time - m.AttackTime >= m.AttackSpeed)
                        {

                            canAdd = false;

                            mciSendString("play playerhurt.wav", null, 0, IntPtr.Zero);

                            m.AttackTime = time;

                            Player.Life = Math.Max(0, Player.Life - m.Attack);

                            life.Value = Player.Life * 100 / 20;

                        }
                        else
                        {

                            canAdd = true;

                        }

                    }
                    
                }

            }

            if (Player.Life == 0)
            {

                form.Update();
                form.Invalidate();
                form.Refresh();

                mciSendString("close music.wav", null, 0, IntPtr.Zero);

                timer1.Enabled = false;

                DialogResult res = MessageBox.Show("Play again?", "Game Over !", MessageBoxButtons.YesNo);

                if (res == DialogResult.Yes)
                {

                    MonstersAttack_Load(sender, e);

                }
                else
                {

                    form.Close();

                }

            }

            if (totCnt == 30)
            {

                if (maxCnt == 10)
                {
                    
                    timer1.Enabled = false;

                    form.BackColor = Color.Red;

                    maxCnt = 20;
                    
                    timer1.Enabled = true;

                }
                
            }

            if (totCnt == 70 && cnt == 0)
            {

                mciSendString("close music.wav", null, 0, IntPtr.Zero);

                timer1.Enabled = false;

                form.Hide();
                
                form2.Show();

            }
            
        }
        
    }
}
