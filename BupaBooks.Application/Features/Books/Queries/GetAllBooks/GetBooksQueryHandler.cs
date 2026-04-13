
using MediatR;

namespace BupaBooks.Application.Features.Books.Queries.GetAllBooks
{
    public class GetBooksQueryHandler : IRequestHandler<GetAllBooksQuery, List<PagedBooksResponse>>
    {

        public async Task<List<PagedBooksResponse>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {

            //TODO: Implement the logic to retrieve books from the data source and map them to the PagedBooksResponse
            var books = new List<PagedBooksResponse>
            {
                new PagedBooksResponse
                {
                    Count = 1,
                    Page = 1,
                    Size = 10,
                    Books = new List<BooksDto>
                    {
                        new BooksDto
                        {

                        }
                    }
                }
            };
            return await Task.FromResult(books);
        }
    }
}
