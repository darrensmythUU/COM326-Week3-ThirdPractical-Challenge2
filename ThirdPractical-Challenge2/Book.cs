using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThirdPractical_Challenge2
{
    public class Book
    {
        // Private Fields
        private string title;
        private string author;
        private string genre;
        private int isbn;
        private int year;
        private string publisher;
        private static int bookCount = 0;

        // Get/Set Constructors
        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Author
        {
            get { return author; }
            set { author = value; }
        }

        public string Genre
        {
            get { return genre; }
            set { genre = value; }
        }

        public int ISBN
        {
            get { return isbn; }
            set { isbn = value; }
        }

        public int Year
        {
            get { return year; }
            set { year = value; }
        }

        public string Publisher
        {
            get { return publisher; }
            set { publisher = value; }
        }

        public static int BookCount
        {
            get { return bookCount; }
        }

        // Constructors for Book object
        public Book()
        {
            this.Title = "Random Book";
            this.Author = "Random Author";
            this.Genre = "Random Genre";
            this.ISBN = bookCount++;
            this.Year = 2025;
            this.Publisher = "Random Publisher";
        }

        public Book(string bookTitle, string bookAuthor, string bookGenre, int bookYear, string bookPublisher)
        {
            this.Title = bookTitle;
            this.Author = bookAuthor;
            this.Genre = bookGenre;
            this.ISBN = bookCount++;
            this.Year = bookYear;
            this.Publisher = bookPublisher;
        }

        // Methods
        public void DisplayInfo()
        {
            Console.WriteLine($"Book Title: {Title}");
            Console.WriteLine($"Book Author: {Author}");
            Console.WriteLine($"Book Genre: {Genre}");
            Console.WriteLine($"Book ISBN: {ISBN}");
            Console.WriteLine($"Book Year: {Year}");
            Console.WriteLine($"Book Publisher: {Publisher}");
            Console.WriteLine();
        }
    }
}