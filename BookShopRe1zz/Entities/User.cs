using BookShopRe1zz.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShopRe1zz.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Password { get; set; }
        public int? BookId { get; set; }
        public Book Book { get; set; } = null;

        public List<Reserved> Reservation { get; set; } = new();

    }
}
