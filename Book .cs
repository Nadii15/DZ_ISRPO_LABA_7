namespace DZ_ISRPO_LABA_7
{
    internal class Book
    {
        public string Title;
        public string Author;
        public int Year;
        public bool IsAvailable;

        public void PrintInfo()
        {
            string ava = IsAvailable ? "Да" : "Нет";
            Console.WriteLine($"Название: \"{Title}\", Автор: {Author}, Год: {Year}, Доступна: {ava}");
        }

        //без параметров
        public Book()
        {
            Title = "Неизвестно";
            Author = "Неизвестно";
            Year = 0;
            IsAvailable = false;
        }


        //с параметрами 
        public Book(string title,string author,int year,bool isAvailable)
        {
            Title = title;
            Author = author;
            Year = year;
            IsAvailable = isAvailable;
        }

    }
}
