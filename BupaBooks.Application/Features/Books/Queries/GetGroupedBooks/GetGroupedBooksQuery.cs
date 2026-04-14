using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Application.Features.Books.Queries.GetGroupedBooks
{
    public sealed class GetGroupedBooksQuery() : IRequest<GroupedBookResponse>
    {
        public bool HardCoverOnly { get; set; }
    }
}
