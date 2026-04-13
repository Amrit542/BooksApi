using BupaBooks.Application.Features.Books.Queries.GetAllBooks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BupaBooksApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BookController : Controller
    {
        private readonly IMediator _mediator;

        public BookController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        //TODO : Implement ProducesResponseType attribute 
        //TODO : add route attribute to the controller and action method      
        public async Task<ActionResult<List<PagedBooksResponse>>> GetAllBooks()
        {
            //TODO: Implement the logic to retrieve all books using the GetAllBooksQuery
            var getAllBooksQuery = new GetAllBooksQuery();
            var booksResponse = await _mediator.Send(getAllBooksQuery);
            return Ok(booksResponse);
        }
    }
}
