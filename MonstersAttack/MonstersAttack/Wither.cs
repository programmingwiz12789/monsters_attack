namespace MonstersAttack
{
    class Wither : Monster
    {

        private int downTime, idleTime;

        public Wither(int x, int y)
        {

            this.x = x;
            this.y = y;

            life = 100;
            attackTime = 0;
            defense = 4;
            moveSpeed = 50;
            attackSpeed = 2;
            points = 50;
            downTime = 60;
            idleTime = -1;

        }

        public int DownTime { get => downTime; set => downTime = value; }
        public int IdleTime { get => idleTime; set => idleTime = value; }

    }

}
