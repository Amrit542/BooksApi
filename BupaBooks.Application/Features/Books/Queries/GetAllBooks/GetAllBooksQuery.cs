

using MediatR;

namespace BupaBooks.Application.Features.Books.Queries.GetAllBooks
{
    public class GetAllBooksQuery : IRequest<List<PagedBooksResponse>>
    {
    }
}
