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
        //[HttpGet]
        ////TODO : Implement ProducesResponseType attribute 
        ////TODO : add route attribute to the controller and action method      
        //public async Task<ActionResult<List<PagedBooksResponse>>> GetAllBooks()
        //{
        //    //TODO: Implement the logic to retrieve all books using the GetAllBooksQuery
        //    var getAllBooksQuery = new GetAllBooksQuery();
        //    var booksResponse = await _mediator.Send(getAllBooksQuery);
        //    return Ok(booksResponse);
        //}


        [HttpGet]
        public async Task<ActionResult<GroupedBookResponse>> GetBooks(
            [FromQuery]bool hardCoverOnly = false,
            CancellationToken cancellationToken = default)
        {
            //TODO : possibility of fluent validation - remove if not needed
            //TODO : handle exception in middleware 
            var query = new GetGroupedBooksQuery
            {
                HardCoverOnly = hardCoverOnly
            };
            var response = await _mediator.Send(query, cancellationToken);
            return Ok(response);

        }




    }
}
