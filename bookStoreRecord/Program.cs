using System;
namespace bookStoreRecord
{
    class Program
    {
    public record Book(int Id, string Title, string Author, double Price);
        public static void Main()
        {
            Book book = new(1, "Eragon", "Christopher Paolini", 35.99);
            Console.WriteLine(book);
            Book book2 = new(2, "Eldest", "Christopher Paolini", 35.99);
            Console.WriteLine(book2);
            Book book3 = new(3, "Brisingr", "Christopher Paolini", 35.99);
            Console.WriteLine(book3);
        }
    }
}
