using BupaBooks.Application.Features.Books.Queries.GetGroupedBooks;
using BupaBooks.Domain.Entities.Books;
using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Application.ViewModels
{
    internal static class BookViewModelMapper
    {

        public static BookOwnerVM ToOwnerVM(BookOwner domainBookOwner)
        {
            if (domainBookOwner is null)
                return null;

            var books = domainBookOwner.Books?
                .Select(book => CreateViewModelBook(book))
                .ToList();

            return CreateViewModelBookOwner(domainBookOwner, books ?? new List<BookVM>());
        }

        public static BookVM ToBookVM(BookRow bookrow)
        {
            if (bookrow is null)
                return null; 

            return CreateViewModelBook(bookrow);
        }

        private static BookVM CreateViewModelBook(Book book)
        {
            if (book is null)
                return null;

            return new BookVM
            {
                Name = book.Name,
            };
        }

        private static BookVM CreateViewModelBook(BookRow book)
        {
            if (book is null)
                return null;

            return new BookVM
            {
                Name = book.Book.Name,
                Type = book.Book.Type,
            };
        }

        private static BookOwnerVM CreateViewModelBookOwner(BookOwner dto, List<BookVM> viewModelBooks)
        {
            //TODO : move this to common Sytem.Object  implementation 
            if (dto is null)
                return default;

            return new BookOwnerVM
            {
                Name = dto.Name,
                Books = viewModelBooks
            };
        }
    }
}
