using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace BupaBooks.Infrastructure.BooksApi.JsonModels
{
    internal class BookOwnerDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        
        [JsonPropertyName("age")]
        public int Age { get; set; }

        [JsonPropertyName("books")]
        public IReadOnlyList<BookDto> Books { get; set; }
    }
}
