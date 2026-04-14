using BupaBooks.Application.Abstractions;
using BupaBooks.Application.Services;
using BupaBooks.Application.ViewModels;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BupaBooks.Application.Features.Books.Queries.GetGroupedBooks
{
    public class GetGroupedBooksQueryHandler : IRequestHandler<GetGroupedBooksQuery, GroupedBookResponse>
    {
        private readonly IBookReaderClient _bookReaderClient;
        private readonly IBookGroupingService _bookGroupingService;

        public GetGroupedBooksQueryHandler(IBookReaderClient bookReaderClient, IBookGroupingService bookGroupingService )
        {
            _bookReaderClient = bookReaderClient;
            _bookGroupingService = bookGroupingService;
        }

        public async Task<GroupedBookResponse> Handle(GetGroupedBooksQuery request, CancellationToken cancellationToken)
        {
            var bookOwners = await _bookReaderClient.GetAllAsync(cancellationToken).ConfigureAwait(false);

            if (bookOwners == null || bookOwners.Count == 0)
            {
                return getEmptyResponse(request);
            }
            var groupedBooks = _bookGroupingService.BuildGroupedBooks(bookOwners, request.HardCoverOnly);

            var groupByCategory = groupedBooks.Groups.ToDictionary(
                    g => g.Key,
                    g => g.Value
                          .Select(d => string.IsNullOrEmpty(d?.Book?.Name) ? string.Empty : d.Book.Name)
                          .OrderBy(name => name)
                          .ToList()
                );


            //var getbooks = GetBooksSorted(groupByCategory);

            return new GroupedBookResponse()
            {
                GroupedBy = groupedBooks.GroupedBy,
                DistinctGroups = groupedBooks.Groups.Keys.ToList(),
                GroupedBooks = groupByCategory
            };
        }

         

        private static GroupedBookResponse getEmptyResponse(GetGroupedBooksQuery request)
        {
            return new GroupedBookResponse()
            {
               DistinctGroups = Array.Empty<string>(),
               GroupedBooks = new Dictionary<string, List<string>>(),
               //GroupedBookWithOwners = new Dictionary<string, IReadOnlyList<BookOwnerVM>>(),
            };
        }
    }
}
