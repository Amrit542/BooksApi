 
namespace BupaBooks.Application.Abstractions
{
    public interface IBookReaderClient
    {
        Task<List<BookOwner>> GetAllAsync(CancellationToken cancellationToken);
    }
}
