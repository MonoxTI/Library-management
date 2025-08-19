using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class Program
    {
       

        static void Main(string[] args)
        {
            Library library = new Library();//object

            // Subscribe to events
            library.BookRented += Library_BookRented;
            library.BookReturned += Library_BookReturned;

            Console.WriteLine("Book Available:\n");
            // Adding some books to the library
            library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", "Fiction", "1925", "Charles Scribner's Sons"));
            library.AddBook(new Book("1984", "George Orwell", "Dystopian", "1949", "Secker & Warburg"));
            library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", "Fiction", "1960", "J.B. Lippincott & Co."));
            library.AddBook(new Book("A Brief History of Time", "Stephen Hawking", "Science", "1988", "Bantam Books"));
            library.AddBook(new Book("The Cat in the Hat", "Dr. Seuss", "Children's", "1957", "Random House"));
            library.AddBook(new Book("Charlotte's Web", "E.B. White", "Children's", "1952", "Harper & Brothers"));
            library.AddBook(new Book("Where the Wild Things Are", "Maurice Sendak", "Children's", "1963", "Harper & Row"));
            library.AddBook(new Book("Green Eggs and Ham", "Dr. Seuss", "Children's", "1960", "Random House"));

            Console.WriteLine("-----------------------------------------------------|");

            Console.WriteLine("Users :\n");
            // Create initial users
            library.AddUser(new User("John", "Doe", 34));
            library.AddUser(new User("Marry", "Jane", 420));

            Console.WriteLine("=====================================================|");

            bool running = true;
            while (running)
            {
                Console.WriteLine("\nLibrary Menu:");
                Console.WriteLine("1. Display All Books");
                Console.WriteLine("2. Display All Rentals");
                Console.WriteLine("3. Rent a Book");
                Console.WriteLine("4. Return a Book");
                Console.WriteLine("5. Find Books by Genre");
                Console.WriteLine("6. Find Books by Author");
                Console.WriteLine("7. Find Books by Publisher");
                Console.WriteLine("8. Add a New Book");
                Console.WriteLine("9. Add a New User");
                Console.WriteLine("10. Display All Users");
                Console.WriteLine("11. Exit");

                Console.WriteLine("-----------------------------------------------------|");
                Console.Write("\nSelect an option: ");
                int x = int.Parse(Console.ReadLine());
                
                switch (x)
                {
                    case 1:
                        library.DisplayAllBooks();
                        break;

                    case 2:
                        library.DisplayAllRentals();
                        break;

                    case 3:
                        Console.WriteLine("-----------------------------------------------------|");
                        Console.Write("Enter your name: ");
                        string rentName = Console.ReadLine();
                        IUser rentUser = library.FindUserByName(rentName);
                        if (rentUser == null)
                        {
                            Console.WriteLine($"User '{rentName}' not found.");
                            break;
                        }

                        Console.Write("Enter book title to rent: ");
                        string bookTitleToRent = Console.ReadLine();
                        Console.Write("Enter due date (yyyy-mm-dd): ");
                        DateTime dueDate;
                        if (DateTime.TryParse(Console.ReadLine(), out dueDate))
                        {
                            library.RentBook(rentUser, bookTitleToRent, dueDate);
                        }
                        else
                        {
                            Console.WriteLine("Invalid date format.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("-----------------------------------------------------|");
                        Console.Write("Enter your name: ");
                        string returnName = Console.ReadLine();
                        IUser returnUser = library.FindUserByName(returnName); // calling the find user by name method 
                        if (returnUser == null)
                        {
                            Console.WriteLine($"User '{returnName}' not found.");
                            break;
                        }

                        Console.Write("Enter book title to return: ");
                        string bookTitleToReturn = Console.ReadLine();
                        library.ReturnBook(returnUser, bookTitleToReturn); // calling the ReturnBook method
                        break;

                    case 5:
                        Console.WriteLine("-----------------------------------------------------|");
                        Console.Write("Enter genre: ");
                        string genre = Console.ReadLine();
                        List<IBook> booksByGenre = library.FindBooksByGenre(genre); // going through the Book list and using the FindbooksbyGenre method 
                        foreach (var book in booksByGenre)
                        {
                            Console.WriteLine(book);
                        }
                        break;

                    case 6:
                        Console.WriteLine("-----------------------------------------------------|");
                        Console.Write("Enter author: ");
                        string author = Console.ReadLine();
                        List<IBook> booksByAuthor = library.FindBooksByAuthor(author);
                        foreach (var book in booksByAuthor)
                        {
                            Console.WriteLine(book);
                        }
                        break;

                    case 7:
                        Console.WriteLine("-----------------------------------------------------|");
                        Console.Write("Enter publisher: ");
                        string publisher = Console.ReadLine();
                        List<IBook> booksByPublisher = library.FindBooksByPublisher(publisher);
                        foreach (var book in booksByPublisher)
                        {
                            Console.WriteLine(book);
                        }
                        break;

                    case 8:
                        Console.WriteLine("-----------------------------------------------------|");
                        Console.Write("Enter book title: ");
                        string newBookTitle = Console.ReadLine();
                        Console.Write("Enter author: ");
                        string newBookAuthor = Console.ReadLine();
                        Console.Write("Enter genre: ");
                        string newBookGenre = Console.ReadLine();
                        Console.Write("Enter publish date: ");
                        string newBookPublishDate = Console.ReadLine();
                        Console.Write("Enter publisher: ");
                        string newBookPublisher = Console.ReadLine();
                        Console.WriteLine("\n-----------------------------------------------------|");
                        library.AddBook(new Book(newBookTitle, newBookAuthor, newBookGenre, newBookPublishDate, newBookPublisher));
                        Console.WriteLine("-----------------------------------------------------|");
                        break;

                    case 9:
                        Console.WriteLine("-----------------------------------------------------|");
                        Console.Write("Enter user name: ");
                        string newUserName = Console.ReadLine();
                        Console.Write("Enter surname: ");
                        string newUserSurname = Console.ReadLine();
                        Console.Write("Enter ID: ");
                        
                        int newUserID;
                        if (int.TryParse(Console.ReadLine(), out newUserID))
                        {
                            Console.WriteLine("\n-----------------------------------------------------|");
                            library.AddUser(new User(newUserName, newUserSurname, newUserID));
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID format.");
                        }
                        Console.WriteLine("-----------------------------------------------------|");
                        break;

                    case 10:
                        library.DisplayAllUsers();
                        break;

                    case 11:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private static void Library_BookRented(IBook book, IUser user)
        {
            Console.WriteLine($"Event: Book '{book.Title}' rented by {user.Name}.");
        }

        private static void Library_BookReturned(IBook book, IUser user)
        {
            Console.WriteLine($"Event: Book '{book.Title}' returned by {user.Name}.");
        }
    }
}