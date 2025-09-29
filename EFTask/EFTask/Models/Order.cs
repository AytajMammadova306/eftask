using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFTask.Models
{
    internal class Order:BaseEntity
    {
        public bool IsSuccesfull { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserId { get; set; }
        public User user { get; set; }
        public int AppProductId { get; set; }
        public AppProduct appProduct { get; set; }

    }
}
