using BupaBooks.Application.Responses;
using BupaBooks.Application.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Application.Features.Books.Queries.GetAllBooks
{
    public class PagedBooksResponse : BaseResponse
    {
        //TODO: try to use offset and limit instead of page and size for pagination
        public int Count { get; set; }

        public int Page { get; set; }

        public int Size { get; set; }

        public List<BookOwnerVM> BookOwners { get; set; }
    }
}
