using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Domain.Entities.Books
{
    public class Book
    {
        public string Name { get; set; }
        public string Type { get; set; }
    }

    public class BookOwner
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Book> Books { get; set; }
    }

}
