using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Infrastructure.BooksApi
{
    public class BooksApiOptions
    {
        public const string SectionName = "BooksApi";

        /// <summary>
        /// Base URL of the Books API. For example: https://localhost:5001/api/v1
        /// </summary>
        public Uri BaseUrl { get; set; }

        /// <summary>
        /// Relative path to the endpoint for retrieving book details. For example: /books
        /// </summary>
        public string OwnersEndpoint { get; set; }

        /// <summary>
        /// Gets or sets the maximum duration, in seconds, to wait before the operation times out.
        /// </summary>
        public int TimeoutInSeconds { get; set; } = 60;
    }
}
