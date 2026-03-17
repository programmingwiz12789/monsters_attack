namespace MonstersAttack
{
    class Player
    {

        private static int life = 20, score = 0, attack = 3;
        private static int x, y;
        
        public static int Life { get => life; set => life = value; }
        public static int Score { get => score; set => score = value; }
        public static int Attack { get => attack; set => attack = value; }
        public static int X { get => x; set => x = value; }
        public static int Y { get => y; set => y = value; }

    }
}
