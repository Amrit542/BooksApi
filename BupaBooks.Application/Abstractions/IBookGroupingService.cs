using BupaBooks.Application.Features.Books.Queries.GetGroupedBooks;
using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Application.Abstractions
{
    public interface IBookGroupingService
    {
        GroupedBooks BuildGroupedBooks(List<BookOwner> bookOwners, bool hardCoverOnly);
    }
}
