namespace MonstersAttack
{
    class WitherSkull
    {

        private int x, y;
        private int speed, damage;
        private bool gone;

        public WitherSkull(int x, int y)
        {
            this.X = x;
            this.Y = y;

            speed = 50;
            damage = 8;
            gone = false;
        }

        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }
        public int Speed { get => speed; set => speed = value; }
        public int Damage { get => damage; set => damage = value; }
        public bool Gone { get => gone; set => gone = value; }

    }
}
