using BupaBooks.Application.Features.Books.Queries.GetAllBooks;
using BupaBooks.Application.Features.Books.Queries.GetGroupedBooks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BupaBooksApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BooksController : Controller
    {
        private readonly IMediator _mediator;

        public BooksController(IMediator mediator)
        {
            _mediator = mediator;
        } 

        [HttpGet]
        [Route("GetBooks")]
        public async Task<ActionResult<GroupedBookResponse>> GetBooks(
            [FromQuery]bool hardCoverOnly = false,
            CancellationToken cancellationToken = default)
        { 
            var query = new GetGroupedBooksQuery
            {
                HardCoverOnly = hardCoverOnly
            };
            var response = await _mediator.Send(query, cancellationToken);
            return Ok(response);

        } 
    }
}
