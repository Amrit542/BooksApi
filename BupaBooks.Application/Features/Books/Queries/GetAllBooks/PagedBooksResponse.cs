using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Application.Features.Books.Queries.GetAllBooks
{
    public class PagedBooksResponse
    {
        public int Count { get; set; }

        public int Page { get; set; }

        public int Size { get; set; }

        public ICollection<BooksDto> Books { get; set; }
    }
}
