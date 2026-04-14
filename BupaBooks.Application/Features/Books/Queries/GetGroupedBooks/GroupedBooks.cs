using BupaBooks.Domain.Entities.Books;
using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Application.Features.Books.Queries.GetGroupedBooks
{
    public class GroupedBooks
    {
        public string GroupedBy { get; set; }

        public Dictionary<string,List<BookRow>> Groups { get; set; }
    }

    public class BookRow
    {
        public Book Book { get; set; }

        public BookOwner BookOwner { get; set; }
    }
}
