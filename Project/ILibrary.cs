using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal interface ILibrary
    {
        void AddBook(IBook book);
        void RentBook(IUser user, string bookTitle, DateTime dueDate);
        void ReturnBook(IUser user, string bookTitle);
        void DisplayAllBooks();
        void DisplayAllRentals();
        List<IBook> FindBooksByGenre(string genre); //list
        List<IBook> FindBooksByAuthor(string author); //list
        List<IBook> FindBooksByPublisher(string publisher); //list
        void AddUser(IUser user);
        IUser FindUserByName(string name);
        void DisplayAllUsers();
    }
}
