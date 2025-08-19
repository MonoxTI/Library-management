using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Project
{
    internal interface IUser
    {
        // inter face class that contains the properties of the User
        
         string Name { get; set; }
        string Surname { get; set; }
         int ID { get; set; }
      
    }
}
