namespace MonstersAttack
{
    class Spider : Monster
    {
        
        public Spider(int x, int y)
        {

            this.x = x;
            this.y = y;

            life = 10;
            attackTime = -1;
            attack = 3;
            defense = 4;
            moveSpeed = 12;
            attackSpeed = 1;
            points = 1;

        }

    }
}
