using ThirdPractical_Challenge2;

class Program
{
    static void Main(string[] args)
    {
        Book book1 = new Book();
        Book book2 = new Book("Harry Potter and the Philosopher's Stone", "JK Rowling", "Fantasy", 1997, "Bloomsbury");

        book1.DisplayInfo();
        book2.DisplayInfo();
    }
}