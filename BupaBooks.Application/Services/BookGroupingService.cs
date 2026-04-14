using BupaBooks.Application.Features.Books.Queries.GetGroupedBooks;
using BupaBooks.Application.Options;
using BupaBooks.Domain.Entities.Books; 
using Microsoft.Extensions.Options; 

namespace BupaBooks.Application.Services
{
    //TODO: move to Abstractions
    public interface IBookGroupingService
    {
       GroupedBooks BuildGroupedBooks(List<BookOwner> bookOwners, bool hardCoverOnly);
    }
    public class BookGroupingService : IBookGroupingService
    {
        private readonly GroupBookOptions _groupOptions;

        private const string GroupedByAge = "Age";
        private const string GroupAdults = "Adults";
        private const string GroupChildren = "Children";

        public BookGroupingService(IOptions<GroupBookOptions> options)
        {
            _groupOptions = options.Value;
        }

        public GroupedBooks BuildGroupedBooks(List<BookOwner> bookOwners, bool hardCoverOnly)
        {
            var adultMinAge = _groupOptions.AdultMinAge;
            var filtertypes = Filters.GetFilterType(isHardCover: hardCoverOnly);
            var filtertypesLength = filtertypes.Length;
            string SelectOwnerAgeBand(BookOwner owner) => owner.Age >= adultMinAge ? GroupAdults : GroupChildren;
            bool FilterBookType(BookOwner owner, Book book) => FilterBook(book.Type, filtertypes, filtertypesLength);

            return CatalogGroupBuilder.GroupBooks(GroupedByAge,
                bookOwners,
                SelectOwnerAgeBand,
                FilterBookType
                );
        }

        private static bool FilterBook(string? type, string[] matchTypes, int matchTypesLength)
        {
            if (matchTypes is null || matchTypes.Length == 0 || type is null) return true;//no filter
            for (int i = 0; i < matchTypesLength; i++)
            {
                if(string.Equals(type?.Trim(), matchTypes[i], StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }
    }

    internal static class CatalogGroupBuilder
    {
        //TODO: Move this to a separate class and make it more generic
        private const string GroupedByAge = "Age";

        public static GroupedBooks GroupBooks( string groupedBy,
            IReadOnlyList<BookOwner> bookOwners,
            Func<BookOwner,string> resolveGroupKeys,
            Func<BookOwner,Book,bool> includeBook)
        {
            var groupedBooks = new GroupedBooks();

            groupedBooks.GroupedBy = GroupedByAge;
            groupedBooks.Groups = new Dictionary<string, List<BookRow>>();

            if (bookOwners == null || bookOwners.Count ==0)
            {
                return groupedBooks;
            }
            foreach (var owner in bookOwners)
            {
                if (owner is null || owner.Books == null || owner.Books.Count == 0)
                {
                    continue;
                }

                var groupKey = resolveGroupKeys(owner);

                if(string.IsNullOrEmpty(groupKey))
                {
                    continue; 
                }

                foreach (var book in owner.Books)
                {
                    if (book is null || !includeBook(owner, book))
                    {
                        continue;
                    }
                    var name = book.Name?.Trim();
                    if (string.IsNullOrEmpty(name))
                    {
                        continue;
                    }
                    
                    if(!groupedBooks.Groups.TryGetValue(groupKey, out var bookRows))
                    {
                        bookRows = new List<BookRow>();
                        groupedBooks.Groups[groupKey] = bookRows;
                    }

                    bookRows.Add(new BookRow()
                    {
                        Book = book,
                        BookOwner = owner,
                    }); 
                    //TODO : turn the result into alphabetical order by book name.
                }
            }
            return groupedBooks;
        }
    }
}
