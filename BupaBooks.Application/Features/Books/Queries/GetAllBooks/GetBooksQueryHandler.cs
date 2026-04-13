
using BupaBooks.Application.Abstractions;
using BupaBooks.Application.ViewModels;
using MediatR;

namespace BupaBooks.Application.Features.Books.Queries.GetAllBooks
{
    public class GetBooksQueryHandler : IRequestHandler<GetAllBooksQuery, PagedBooksResponse>
    {
        private readonly IBookReaderClient _bookReaderClient;

        public GetBooksQueryHandler(IBookReaderClient bookReaderClient)
        {
            _bookReaderClient = bookReaderClient;
        }

        public async Task<PagedBooksResponse> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            // TODO:Try to return yielded data from the book reader client, if it fails, return an empty list
            var bookOwners = await _bookReaderClient.GetAllAsync(cancellationToken);

            if (bookOwners == null || bookOwners.Any() == false)
            {
                //TODO: Create an empty list of PagedBooksResponse and return it
            }

            var bookOwnersVM = bookOwners.ConvertAll(bo => BookViewModelMapper.ToOwnerVM(bo));
            //TODO: IMplement pagination logic here, for now, we will return all the books in one page
            var pagedBooksResponses = new PagedBooksResponse()
            {
                Page = 0,
                Count = bookOwners.Count,
                BookOwners = bookOwnersVM,

            };  
            return pagedBooksResponses; 
        }
    }
}
