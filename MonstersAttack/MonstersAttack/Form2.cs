using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static MonstersAttack.Globals;
using System.Runtime.InteropServices;

namespace MonstersAttack
{
    public partial class BossFight : Form
    {

        [DllImport("winmm.dll")]
        private static extern long mciSendString(
                                                string command,
                                                StringBuilder returnValue,
                                                int returnLength,
                                                IntPtr winHandle);

        private Form form;
        private Image player = Image.FromFile("player.jpg");
        private Image wither = Image.FromFile("wither.jpg");
        private Image witherskull = Image.FromFile("witherskull.jpg");
        private Wither boss;
        private int time, musicTime;
        private bool canAdd;

        List<WitherSkull> skulls;

        public BossFight()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public void Form2_Load(object sender, EventArgs e)
        {

            MessageBox.Show("A,D,E -> Left,Right,Attack\nAvoid the skulls !", "Boss");

            form = this;

            form.StartPosition = FormStartPosition.CenterScreen;

            this.CreateGraphics().Clear(Color.Aqua);

            Player.Life = 20;

            Player.Score = 0;

            scoreLbl.Text = "Score : " + Player.Score;

            life.Value = 100;

            timer2.Enabled = true;
            
            time = 0;

            musicTime = 0;

            canAdd= true;

            Random rn = new Random();

            Player.X = rn.Next(0, this.Width - 55);
            Player.Y = this.Height - 100;

            bossLife.Value = 100;

            boss = new Wither(rn.Next(0, this.Width - 100), 50);

            skulls = new List<WitherSkull>();

            this.Update();
            this.Invalidate();
            this.Refresh();

            mciSendString("play boss.wav", null, 0, IntPtr.Zero);

        }

        private void Form2_Paint(object sender, PaintEventArgs e)
        {

            if (Player.Life > 0)
            {

                e.Graphics.DrawImage(player, Player.X, Player.Y);

            }

            if (boss.Life > 0)
            {

                e.Graphics.DrawImage(wither, boss.X, boss.Y);

            }

            foreach (WitherSkull w in skulls)
            {

                if (!w.Gone)
                {

                    e.Graphics.DrawImage(witherskull, w.X, w.Y);

                }
                
            }
            
        }

        private void BossFight_KeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyData == Keys.A)
            {

                Player.X = Math.Max(0, Player.X - 10);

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

                if (Math.Abs(Player.X - boss.X) <= 10
                    && Math.Abs(Player.Y - boss.Y) <= 10)
                {

                    string temp;

                    canAdd = false;

                    boss.Life = Math.Max(0, boss.Life - (boss.Defense - Player.Attack));

                    bossLife.Value = boss.Life;

                    if (boss.Life > 0)
                    {

                        temp = "witherhurt.wav";

                    }
                    else
                    {

                        temp = "witherdeath.wav";

                    }

                    mciSendString("play " + temp, null, 0, IntPtr.Zero);

                }
                else
                {

                    canAdd = true;

                }

                if (boss.Life == 0)
                {

                    mciSendString("close boss.wav", null, 0, IntPtr.Zero);

                    timer2.Enabled = false;

                    Player.Score += boss.Points;

                    scoreLbl.Text = "Score : " + Player.Score;

                    form.Update();
                    form.Invalidate();
                    form.Refresh();

                    DialogResult res = MessageBox.Show("Play again ?", "You win !", MessageBoxButtons.YesNo);

                    if (res == DialogResult.Yes)
                    {

                        form.Hide();

                        form1.Show();

                    }
                    else
                    {

                        form.Close();

                    }

                }

            }

        }

        private void timer2_Tick(object sender, EventArgs e)
        {

            time++;

            if (canAdd)
            {

                musicTime++;

            }
            
            if (musicTime > 85)
            {

                musicTime = 0;

                mciSendString("close boss.wav", null, 0, IntPtr.Zero);

                mciSendString("play boss.wav", null, 0, IntPtr.Zero);

            }

            if (time % 10 == 0)
            {

                Player.Life = Math.Min(20, Player.Life + 1);

                life.Value = Player.Life * 100 / 20;

            }
            
            Random rn = new Random();

            int prob = rn.Next(0, 10);

            if (prob == 0)
            {

                canAdd = false;

                mciSendString("play withersound1.wav", null, 0, IntPtr.Zero);

            }
            else if (prob == 1)
            {

                canAdd = false;

                mciSendString("play withersound2.wav", null, 0, IntPtr.Zero);

            }
            else if (prob == 2)
            {

                canAdd = false;

                mciSendString("play withersound3.wav", null, 0, IntPtr.Zero);

            }
            else if (prob == 3)
            {

                canAdd = false;

                mciSendString("play withersound4.wav", null, 0, IntPtr.Zero);

            }
            else
            {

                canAdd = true;

            }

            if (time >= boss.DownTime)
            {

                if (boss.IdleTime == -1)
                {

                    if (boss.Y < form.Height - 100)
                    {

                        boss.Y = Math.Min(form.Height - 100, boss.Y + boss.MoveSpeed);

                        form.Update();
                        form.Invalidate();
                        form.Refresh();

                    }
                    else
                    {

                        boss.IdleTime = time;

                    }

                }
                else
                {

                    if (time - boss.IdleTime >= 5)
                    {

                        boss.Y = Math.Max(50, boss.Y - boss.MoveSpeed);

                        form.Update();
                        form.Invalidate();
                        form.Refresh();

                    }

                    if (boss.Y == 50)
                    {

                        boss.DownTime += 100;

                        boss.IdleTime = -1;

                    }

                }
                
            }
            else
            {

                if (boss.X < Player.X || boss.X > Player.X + 100)
                {

                    int dx = (Math.Abs(Player.X - boss.X) / (Player.X - boss.X)) * boss.MoveSpeed;

                    canAdd = true;

                    boss.X = Math.Max(0, Math.Min(form.Width - 100, boss.X + dx));

                    form.Update();
                    form.Invalidate();
                    form.Refresh();

                }
                else
                {

                    skulls.Add(new WitherSkull(boss.X, boss.Y + 30));

                    canAdd = false;

                    mciSendString("play withershoot.wav", null, 0, IntPtr.Zero);

                    form.Update();
                    form.Invalidate();
                    form.Refresh();

                }
                
            }

            foreach (WitherSkull w in skulls)
            {

                w.Y += w.Speed;

                if (w.Y > form.Height - 30)
                {

                    w.Gone = true;

                }

                if (!w.Gone)
                {
                    
                    if (w.X >= Player.X - 30 && w.X <= Player.X + 30 && w.Y + 30 >= Player.Y)
                    {

                        w.Gone = true;

                        canAdd = false;

                        mciSendString("play explodesound.wav", null, 0, IntPtr.Zero);

                        Player.Life = Math.Max(0, Player.Life - w.Damage);

                        life.Value = Player.Life * 100 / 20;
                        
                    }
                    else
                    {

                        canAdd = true;

                    }

                    form.Update();
                    form.Invalidate();
                    form.Refresh();

                }

            }

            if (Player.Life == 0)
            {

                form.Update();
                form.Invalidate();
                form.Refresh();

                mciSendString("close boss.wav", null, 0, IntPtr.Zero);

                timer2.Enabled = false;

                DialogResult res = MessageBox.Show("Play again?", "Game Over !", MessageBoxButtons.YesNo);

                if (res == DialogResult.Yes)
                {

                    form.Hide();
                    
                    form1.Show();

                }
                else
                {

                    form.Close();

                }

            }
            
        }
        
    }
}
