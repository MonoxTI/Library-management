using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal interface IRent
    {
        // inter face class that contains the properties of the rent
        IBook Book { get; set; }
        IUser User { get; set; }
        DateTime RentalDate { get; set; }
        DateTime DueDate { get; set; }
    }
}
