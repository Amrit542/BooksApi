namespace BupaBooks.Application.Features.Books.Queries.GetGroupedBooks
{
    public class GroupedBookResponse : BaseResponse
    {
        public string GroupedBy { get; set; }

        public IReadOnlyList<string> DistinctGroups { get; set; }

        public Dictionary<string, List<string>> GroupedBooks { get; set; }

        //public Dictionary<string, IReadOnlyList<BookOwnerVM>> GroupedBookWithOwners { get; set; }

    }
}
