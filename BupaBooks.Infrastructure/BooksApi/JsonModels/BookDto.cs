using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace BupaBooks.Infrastructure.BooksApi.JsonModels
{
    internal class BookDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("type")] 
        public string Type { get; set; }
    }
}
