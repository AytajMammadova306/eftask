using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFTask.Models
{
    internal class Company:BaseEntity
    {
        public static int _count = 0;
        public string Name { get; set; }
        public int? OwnerId { get; set; }
        public List<AppProduct> AppProducts { get; set; } = new();


        public Company()
        {
            _count++;
            Id = _count;
        }
    }
}
