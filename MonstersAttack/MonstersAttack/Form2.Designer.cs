namespace MonstersAttack
{
    partial class BossFight
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.lifeLbl = new System.Windows.Forms.Label();
            this.life = new System.Windows.Forms.ProgressBar();
            this.scoreLbl = new System.Windows.Forms.Label();
            this.bossLife = new System.Windows.Forms.ProgressBar();
            this.bossLifeLbl = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // timer2
            // 
            this.timer2.Interval = 1000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // lifeLbl
            // 
            this.lifeLbl.AutoSize = true;
            this.lifeLbl.Location = new System.Drawing.Point(867, 9);
            this.lifeLbl.Name = "lifeLbl";
            this.lifeLbl.Size = new System.Drawing.Size(35, 20);
            this.lifeLbl.TabIndex = 5;
            this.lifeLbl.Text = "Life";
            // 
            // life
            // 
            this.life.Location = new System.Drawing.Point(908, 9);
            this.life.Name = "life";
            this.life.Size = new System.Drawing.Size(148, 20);
            this.life.TabIndex = 4;
            this.life.Value = 100;
            // 
            // scoreLbl
            // 
            this.scoreLbl.AutoSize = true;
            this.scoreLbl.Location = new System.Drawing.Point(12, 9);
            this.scoreLbl.Name = "scoreLbl";
            this.scoreLbl.Size = new System.Drawing.Size(72, 20);
            this.scoreLbl.TabIndex = 3;
            this.scoreLbl.Text = "Score : 0";
            // 
            // bossLife
            // 
            this.bossLife.Location = new System.Drawing.Point(116, 34);
            this.bossLife.Name = "bossLife";
            this.bossLife.Size = new System.Drawing.Size(738, 37);
            this.bossLife.TabIndex = 6;
            this.bossLife.Value = 100;
            // 
            // bossLifeLbl
            // 
            this.bossLifeLbl.AutoSize = true;
            this.bossLifeLbl.Location = new System.Drawing.Point(456, 11);
            this.bossLifeLbl.Name = "bossLifeLbl";
            this.bossLifeLbl.Size = new System.Drawing.Size(55, 20);
            this.bossLifeLbl.TabIndex = 7;
            this.bossLifeLbl.Text = "Wither";
            // 
            // BossFight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Aqua;
            this.ClientSize = new System.Drawing.Size(1068, 598);
            this.Controls.Add(this.bossLifeLbl);
            this.Controls.Add(this.bossLife);
            this.Controls.Add(this.lifeLbl);
            this.Controls.Add(this.life);
            this.Controls.Add(this.scoreLbl);
            this.KeyPreview = true;
            this.Name = "BossFight";
            this.Text = "Boss Fight";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form2_Paint);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.BossFight_KeyUp);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Label lifeLbl;
        private System.Windows.Forms.ProgressBar life;
        private System.Windows.Forms.Label scoreLbl;
        private System.Windows.Forms.ProgressBar bossLife;
        private System.Windows.Forms.Label bossLifeLbl;
    }
}