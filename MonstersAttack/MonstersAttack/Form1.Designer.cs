namespace MonstersAttack
{
    partial class MonstersAttack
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
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.scoreLbl = new System.Windows.Forms.Label();
            this.life = new System.Windows.Forms.ProgressBar();
            this.lifeLbl = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // scoreLbl
            // 
            this.scoreLbl.AutoSize = true;
            this.scoreLbl.Location = new System.Drawing.Point(12, 9);
            this.scoreLbl.Name = "scoreLbl";
            this.scoreLbl.Size = new System.Drawing.Size(72, 20);
            this.scoreLbl.TabIndex = 0;
            this.scoreLbl.Text = "Score : 0";
            // 
            // life
            // 
            this.life.Location = new System.Drawing.Point(908, 9);
            this.life.Name = "life";
            this.life.Size = new System.Drawing.Size(148, 20);
            this.life.TabIndex = 1;
            this.life.Value = 100;
            // 
            // lifeLbl
            // 
            this.lifeLbl.AutoSize = true;
            this.lifeLbl.Location = new System.Drawing.Point(867, 9);
            this.lifeLbl.Name = "lifeLbl";
            this.lifeLbl.Size = new System.Drawing.Size(35, 20);
            this.lifeLbl.TabIndex = 2;
            this.lifeLbl.Text = "Life";
            // 
            // MonstersAttack
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Aqua;
            this.ClientSize = new System.Drawing.Size(1068, 598);
            this.Controls.Add(this.lifeLbl);
            this.Controls.Add(this.life);
            this.Controls.Add(this.scoreLbl);
            this.KeyPreview = true;
            this.Name = "MonstersAttack";
            this.Text = "Monsters Attack";
            this.Load += new System.EventHandler(this.MonstersAttack_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.MonstersAttack_Paint);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.MonstersAttack_KeyUp);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label scoreLbl;
        private System.Windows.Forms.ProgressBar life;
        private System.Windows.Forms.Label lifeLbl;
    }
}

