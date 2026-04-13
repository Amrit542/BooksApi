using BupaBooks.Domain.Entities.Books;
//TODO: move the references to global usings

namespace BupaBooks.Application.Abstractions
{
    public interface IBookReaderClient
    {
        Task<List<BookOwner>> GetAllAsync(CancellationToken cancellationToken);
    }
}
