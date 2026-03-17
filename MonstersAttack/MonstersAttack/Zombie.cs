namespace MonstersAttack
{
    class Zombie : Monster
    {
        
        public Zombie(int x, int y)
        {

            this.x = x;
            this.y = y;

            life = 20;
            attackTime = -1;
            attack = 5;
            defense = 6;
            moveSpeed = 10;
            attackSpeed = 3;
            points = 5;

        }

    }
}
