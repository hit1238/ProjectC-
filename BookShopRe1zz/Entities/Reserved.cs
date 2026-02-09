using BookShopRe1zz.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShopRe1zz.Entities
{
    public class Reserved
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }

        public string DateTime { get; set; }
    }
}
