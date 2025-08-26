using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Lecture_n
{
    class Book
    {
        int bookId;
        string bookTitle;
        string bookAuthor;
        int bookPrice;
        public Book(int id, string title, string author, int price)//parameterized constructor
        {
            Console.WriteLine("Parameterized Constructor Called");
            this.bookId = id;
            this.bookTitle = title;
            this.bookAuthor = author;
            this.bookPrice = price;
        }
        public Book()//defaul constructor
        {
            Console.WriteLine("Default Constructor Called");
            Console.WriteLine("Enter Book ID ");
            bookId = Convert.ToInt32((Console.ReadLine()));
            Console.WriteLine("Enter Book Title ");
            bookTitle = Console.ReadLine();
            Console.WriteLine("Enter Book Author ");
            bookAuthor = Console.ReadLine();
            Console.WriteLine("Enter Book Price ");
            bookPrice = Convert.ToInt32((Console.ReadLine()));
        }
        public Book(Book b)
        {
            bookId = b.bookId;
            bookTitle = b.bookTitle;
            bookAuthor = b.bookAuthor;
            bookPrice = b.bookPrice;
        }
        static Book()
        {
            Console.WriteLine("Static Constructor Called");
        }
        public void showData()
        {
            Console.WriteLine("Book ID: " + bookId);
            Console.WriteLine("Book Title: " + bookTitle);
            Console.WriteLine("Book Author: " + bookAuthor);
            Console.WriteLine("Book Price: " + bookPrice);
        }
    }
    internal class DemoCon2
    {
        public static void Main(string[] args)
        {
            //Student s1 = new Student();//default constructor
            //s1.showData();  
            //Student s2 = new Student();
            //s2.showData();
            //Student s3 = new Student();
            //s3.showData();
            //Student s4 = new Student(101, "John Doe");//parameterized constructor
            //s4.showData();
            //int x = 458;
            //string y = "Jane Smith";
            //Student s5 = new Student(x, y);
            //s5.showData();
            //Student s6 = new Student(s4);//copy constructor
            //s6.showData();
            //Student s7 = new Student();
            //s7.showData();
            Book[] s = new Book[2];
            for (int i = 0; i < s.Length; i++)
            {
                Console.WriteLine("Enter Details for Book  " + (i + 1));
                s[i] = new Book();
            }
            for (int i = 0; i < s.Length; i++)
            {
                Console.WriteLine("Details of Book " + (i + 1) + ":");
                s[i].showData();
            }
        }
    }
}