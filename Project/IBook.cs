
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal interface IBook
    {
        // inter face class that contains the properties of the books
        string Title { get; set; }
        string Author { get; set; }
        string Genre { get; set; }
        string PublishDate { get; set; }
        string Publisher { get; set; }
        bool IsRented { get; set; }


    }
}
