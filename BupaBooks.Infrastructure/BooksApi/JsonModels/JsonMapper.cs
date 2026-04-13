using Domain = BupaBooks.Domain.Entities.Books;

namespace BupaBooks.Infrastructure.BooksApi.JsonModels
{
    internal static class JsonMapper
    {
        public static Domain.Entities.Books.BookOwner ToOwner(BookOwnerDto dto)
        {
            if (dto is null)
                return null;

            var books = dto.Books?
                .Select(book => CreateDomainBook(book))
                .ToList();

            return CreateDomainBookOwner(dto, books ?? new List<Domain.Entities.Books.Book>());

        }

        private static Domain.Entities.Books.Book CreateDomainBook(BookDto dto)
        {
            if (dto is null)
                return null;

            return new Domain.Entities.Books.Book
            {
                Name = dto.Name,
                Type = dto.Type
            };
        }

        public static Domain.Entities.Books.BookOwner CreateDomainBookOwner(BookOwnerDto dto, List<Domain.Entities.Books.Book> domainbooks)
        {
            //TODO : move this to common Sytem.Object  implementation 
            if (dto is null)
                return default;

            return new Domain.Entities.Books.BookOwner
            {
                Name = dto.Name, 
                Age = dto.Age,
                Books = domainbooks
            };
        }
    }
}
