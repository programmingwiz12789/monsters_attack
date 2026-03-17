namespace MonstersAttack
{
    class Skeleton : Monster
    {
        
        public Skeleton(int x, int y)
        {

            this.x = x;
            this.y = y;

            life = 20;
            attackTime = -1;
            attack = 5;
            defense = 5;
            moveSpeed = 11;
            attackSpeed = 2;
            points = 3;

        }

    }
}
