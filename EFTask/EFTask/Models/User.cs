using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFTask.Models
{
    internal class User:BaseEntity
    {
        public static int _count = 0;
        public string UserName { get; set; }
        public string Password { get; set; }
        public decimal Balance { get; set; }
        public List<Order> Orders { get; set; } = new();
        public User()
        {
            _count++;
            Id= _count;
        }


    }
}
