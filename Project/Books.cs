using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Project.Book;

namespace Project
{
    internal class Book: IBook
    {
        //properties
            public string Title { get; set; }
            public string Author { get; set; }
            public string Genre { get; set; }
            public string PublishDate { get; set; }
            public string Publisher { get; set; }
            public bool IsRented { get; set; } = false;

        // constructors
            public Book(string title, string author, string genre, string publishDate, string publisher)
            {
                this.Title = title;
                this.Author = author;
                this.Genre = genre;
                this.PublishDate = publishDate;
                this.Publisher = publisher;
            }

            public override string ToString()//method
            {
                return $"Title: {Title}, Author: {Author}, Genre: {Genre}, Publish Date: {PublishDate}, Publisher: {Publisher}, Rented: {IsRented}";
            }
        }
    }

