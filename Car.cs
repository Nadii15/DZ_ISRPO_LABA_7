namespace DZ_ISRPO_LABA_7
{
    internal class Car
    {
        public string Model;
        public int Speed;
        public int MaxSpeed;

        public Car(string model, int maxSpeed)
        {
            this.Model = model; 
            this.Speed = 0;
            this.MaxSpeed = maxSpeed;
        }

        //Ускорение
        public void Accelerate(int delta)
        {
            this.Speed = this.Speed + delta;
            if (this.Speed < this.MaxSpeed)
            {
                this.Speed = this.MaxSpeed;
            }
        }
            //Тормажение
            public void Brake()
            {
                this.Speed = 0;
            }
        
    }
}
