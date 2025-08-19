using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Project.Rent;

namespace Project
{
    internal class Rent : IRent
    {
            public IBook Book { get; set; }
            public IUser User { get; set; }
            public DateTime RentalDate { get; set; }
            public DateTime DueDate { get; set; }

            public Rent(IBook book, IUser user, DateTime dueDate)
            {
                this.Book = book;
                this.User = user;
                this.RentalDate = DateTime.Now;
                this.DueDate = dueDate;
            }

            public override string ToString()
            {
                return $"Book: {Book.Title}, Rented by: {User.Name}, Rental Date: {RentalDate.ToShortDateString()}, Due Date: {DueDate.ToShortDateString()}";
            }
        }
}

