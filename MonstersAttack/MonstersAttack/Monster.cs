namespace MonstersAttack
{
    abstract class Monster
    {
        
        protected int life, attackTime, x, y;
        protected int attack, defense, moveSpeed, attackSpeed, points;

        public int Life { get => life; set => life = value; }
        public int AttackTime { get => attackTime; set => attackTime = value; }
        public int Attack { get => attack; set => attack = value; }
        public int Defense { get => defense; set => defense = value; }
        public int MoveSpeed { get => moveSpeed; set => moveSpeed = value; }
        public int AttackSpeed { get => attackSpeed; set => attackSpeed = value; }
        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }
        public int Points { get => points; set => points = value; }

    }
}
