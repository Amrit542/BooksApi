using BupaBooks.Application.Abstractions;
using BupaBooks.Domain.Entities.Books;
using BupaBooks.Infrastructure.BooksApi.JsonModels;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BupaBooks.Infrastructure.BooksApi
{
    //TODO: Inject httpClient from HttpclientFactory instead
    public class BookReaderClient : IBookReaderClient
    {
        private readonly BooksApiOptions _booksApiOptions;
        private readonly HttpClient _httpClient;

        private static readonly JsonSerializerOptions JsonSerializerOptions = new(JsonSerializerDefaults.Web)
        {
            PropertyNameCaseInsensitive = true
        };

        public BookReaderClient(HttpClient httpClient, IOptions<BooksApiOptions> options)
        {
            _httpClient = httpClient;
            _booksApiOptions = options.Value;

        }

        public async Task<List<BookOwner>> GetAllAsync(CancellationToken cancellationToken)
        {
            //TODO : Move the client post to a seperate service 
            var path = _booksApiOptions.OwnersEndpoint.TrimStart('/');
            using var response = await _httpClient.GetAsync(path, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            if (response.StatusCode == System.Net.HttpStatusCode.NoContent
                || response.Content == null
                || response.Content.Headers.ContentLength == 0)
            {
                return new List<BookOwner>();
            }


            var dtos = await response.Content
                                     .ReadFromJsonAsync<List<BookOwnerDto>>(JsonSerializerOptions, cancellationToken)
                                     .ConfigureAwait(false);
             

            if (dtos is null || dtos.Any() == false )
            {
                return new List<BookOwner>();
            }

            return dtos.ConvertAll(s => JsonMapper.ToOwner(s)); 
        } 
    }
}
