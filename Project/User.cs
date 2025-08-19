using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Project.User;

namespace Project
{
    public class User : IUser
    {

        public string Name { get; set; }
        public string Surname { get; set; }
        public int ID { get; set; }

        public User(string name, string surname, int ID)
        {
            this.Name = name;
            this.Surname = surname;
            this.ID = ID;
        }
        public override string ToString()
        {
            return $"User: {Name}, Surname: {Surname}, ID: {ID}";
        }

    }
    }