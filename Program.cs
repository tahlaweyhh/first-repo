using System;

namespace LibraryManagement
{
    class Member
    {
        // Private fields
        private string name;
        private int memberID;

        // Public properties
        public string Name
        {
            get { return name; }
        }

        public int MemberID
        {
            get { return memberID; }
        }

        // Constructor
        public Member(string name, int memberID)
        {
            this.name = name;
            this.memberID = memberID;
        }

        // Interaction with Book
        public void BorrowBook(Book book)
        {
            if (book.IsAvailable)
            {
                book.IsAvailable = false;
                Console.WriteLine(memberID + "," + name + " borrowed the book " + book.Title);
            }
            else
            {
                Console.WriteLine("Sorry, The book is not available.");
            }
        }

        public void ReturnBook(Book book)
        {
            book.IsAvailable = true;
            Console.WriteLine(memberID + "," + name + " already returned the book " + book.Title);
        }
    }



    class Book
    {
        // Private fields
        private string title;
        private bool isAvailable;

        // Public properties
        public string Title
        {
            get { return title; }
        }

        public bool IsAvailable
        {
            get { return isAvailable; }
            set { isAvailable = value; }
        }

        // Constructor
        public Book(string title)
        {
            this.title = title;
            isAvailable = true;
        }
    }


    class Library
    {
        // Private field
        private string libraryName;

        // Public property
        public string LibraryName
        {
            get { return libraryName; }
        }

        // Constructor
        public Library(string libraryName)
        {
            this.libraryName = libraryName;
        }

        // Interaction with Book
        public void DisplayBookStatus(Book book)
        {
            string status = book.IsAvailable ? "Yes" : "No";
            
            if (book.IsAvailable)
            {
                Console.WriteLine("Book's Title : " + book.Title );
                Console.WriteLine("Yes," + book.Title + " is already available.");
            }
            else
            {
                Console.WriteLine("Book's Title : " + book.Title );
                Console.WriteLine("No," + book.Title + " is not available already.");
            }
        }
        public void DisplayLibraryName()
        {
            Console.WriteLine("---------------- Welcome to" + libraryName + " ----------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create objects
            Library library = new Library(" Royale Library");
            Book book1 = new Book("Object Oriented Programming");
            Member member1 = new Member(" Ayra", 10115022);

            // Show interaction
            library.DisplayLibraryName();
            library.DisplayBookStatus(book1);

            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("\n");
            member1.BorrowBook(book1);
            library.DisplayBookStatus(book1);
            Console.WriteLine("\n");
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("\n");
            member1.ReturnBook(book1);
            library.DisplayBookStatus(book1);
            Console.WriteLine("\n");
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("\n");

            Console.ReadLine();
        }
    }
}
