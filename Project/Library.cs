using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Project.Library;

namespace Project
{
    // Define delegate and event handler
    delegate void BookEventHandler(IBook book, IUser user);
    internal class Library : ILibrary
    {
       
            // list used to store the data
            private List<IBook> books;
            private List<IRent> rentals;
            private List<IUser> users;

            public event BookEventHandler BookRented;
            public event BookEventHandler BookReturned;

            public Library()
            {
                this.books = new List<IBook>();
                this.rentals = new List<IRent>();
                this.users = new List<IUser>();
            }

        
            public void AddBook(IBook book)//method to display add books to the list
            {
                books.Add(book);
                Console.WriteLine($"Book '{book.Title}' added to the library.");
            }
        
            public void AddUser(IUser user)// method to add the user to the list
            {
                users.Add(user);
                Console.WriteLine($"User '{user.Name}' added to the library system.");
            }

            public IUser FindUserByName(string name)// used to find the user within the list (Fiter)
            {
                return users.Find(u => u.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            }

            public void DisplayAllUsers()
            {
                Console.WriteLine("\nAll Users in the Library System:");
                foreach (var user in users)//used to read throught the list and display all the user
                {
                    Console.WriteLine(user);
                }
            }

            public void RentBook(IUser user, string bookTitle, DateTime dueDate) // method to rent a book
            {
                IBook book = books.Find(b => b.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase) && !b.IsRented); // used to find the book (Filter)
                if (book != null)
                {
                    book.IsRented = true;
                    IRent rental = new Rent(book, user, dueDate);
                    rentals.Add(rental);
                    Console.WriteLine($"Book '{bookTitle}' has been rented by {user.Name} until {dueDate.ToShortDateString()}.");
                    OnBookRented(book, user);
                }
                else
                {
                    Console.WriteLine($"Book '{bookTitle}' is not available for rent.");
                }
            }

            public void ReturnBook(IUser user, string bookTitle)// method for when you return your rental book
            {
                IRent rental = rentals.Find(r => r.Book.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase) && r.User.Name.Equals(user.Name, StringComparison.OrdinalIgnoreCase));
                if (rental != null)
                {
                    rental.Book.IsRented = false;
                    rentals.Remove(rental);
                    Console.WriteLine($"Book '{bookTitle}' has been returned by {user.Name}.");
                    OnBookReturned(rental.Book, user);
                }
                else
                {
                    Console.WriteLine($"No record found for '{user.Name}' renting the book '{bookTitle}'.");
                }
            }

            public void DisplayAllBooks()//method to display all the books
            {
                Console.WriteLine("\nAll Books in the Library:");
                foreach (var book in books)
                {
                    Console.WriteLine(book);
                }
            }

            public void DisplayAllRentals()// method to display all the rented books
            {
                Console.WriteLine("\nCurrent Rentals:");
                foreach (var rental in rentals)
                {
                    Console.WriteLine(rental);
                }
            }

            public List<IBook> FindBooksByGenre(string genre)
            {
                return books.FindAll(b => b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));
            }

            public List<IBook> FindBooksByAuthor(string author)
            {
                return books.FindAll(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase));
            }

            public List<IBook> FindBooksByPublisher(string publisher)
            {
                return books.FindAll(b => b.Publisher.Equals(publisher, StringComparison.OrdinalIgnoreCase));
            }

            // Event invokers
            protected virtual void OnBookRented(IBook book, IUser user)
            {
                BookRented?.Invoke(book, user);
            }

            protected virtual void OnBookReturned(IBook book, IUser user)
            {
                BookReturned?.Invoke(book, user);
            }
        }
    }
