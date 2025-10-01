namespace DZ_ISRPO_LABA_7
{
    internal class Dice
    {
        public int _sides;
        public Random random;

        public Dice(int sides = 6)
        {
            this._sides = sides; ;
            this.random = new Random();
        }

        public int Roll()
        {
            return this.random.Next(1, this._sides +1);
        }
    }
}
