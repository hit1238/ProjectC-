using BookShopRe1zz.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShopRe1zz.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Producers { get; set; }
        public int Page { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public int? PreviousBookId { get; set; }
        public Book PreviousBook { get; set; }
        public Book NextBook { get; set; }


        public List<Reserved> Reservation { get; set; } = new();

    }
}
