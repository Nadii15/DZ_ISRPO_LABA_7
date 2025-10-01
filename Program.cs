using System.Threading;
using static System.Net.Mime.MediaTypeNames;

namespace DZ_ISRPO_LABA_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#1
            ////Книга без параметров 
            //Book book1 = new Book();
            // book1.PrintInfo();
            // //Книга с параметрами
            // Book book2 = new Book("Война и мир", "Толстой", 1869, true);
            // book2.PrintInfo();


            //#2
            //BankAccount bankAccount = new BankAccount();
            //bankAccount.AcountNumber = "1234567890";

            //bankAccount.Deposit(1000m); 
            //bankAccount.Withdraw(500m); 
            //bankAccount.PrintBalance(); 


            //#3
            //Car myCar = new Car("Dodge Challenger Demon ",350);
            //myCar.Accelerate(150);
            //Console.WriteLine($"Модель:{myCar.Model},Текущая скорость:{myCar.Speed}км/ч");
            //myCar.Brake();
            //Console.WriteLine($"После тормажения:{myCar.Speed}");


            //#4
            //Dice dice6 = new Dice(6);
            //Dice dice12 = new Dice(12);

            //Console.Write("6-гранный кубик:");
            //for (int i = 0; i < 3; i++)
            //{
            //    if (i > 0) Console.Write(", ");
            //    Console.Write(dice6.Roll());

            //}
            //Console.WriteLine();
            //Console.Write("12-гранный кубик: ");
            //for (int i = 0; i < 3; i++)
            //{
            //    if (i > 0) Console.Write(", ");
            //    Console.Write(dice12.Roll());
            //}
            //Console.WriteLine();


            //#5
            //Character woin = new Character(78, 10);
            //Character mag = new Character(30, 100);
            //Character lyzhnik = new Character(60, 30);

            //woin.Attack();
            //mag.Attack();
            //lyzhnik.Attack();

            //woin.PrintInfo("Воин");
            //mag.PrintInfo("Маг");
            //lyzhnik.PrintInfo("Лучник");
        }
    }
}
