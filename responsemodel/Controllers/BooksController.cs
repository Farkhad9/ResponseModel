using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using responsemodel.Dtos.Request;
using responsemodel.Dtos.Response;
using responsemodel.Models;

namespace responsemodel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class BooksController : ControllerBase
    {
        // Временная "база данных" в памяти
        private static readonly List<Book> _books = new()
    {
        new Book { Id = 1, Title = "Clean Code", Author = "Robert Martin", Description = "About clean code" },
        new Book { Id = 2, Title = "C# in Depth", Author = "Jon Skeet", Description = "Deep dive into C#" }
    };
        private static int _nextId = 3;

        // GET api/books
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<BookResponse>>), 200)]
        public IActionResult GetAll()
        {
            var result = _books.Select(MapToResponse).ToList();
            return Ok(ApiResponse<List<BookResponse>>.Ok(result, "Books retrieved successfully"));
        }

        // GET api/books/1
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<BookResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<BookResponse>), 404)]
        public IActionResult GetById(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);

            if (book is null)
                return NotFound(ApiResponse<BookResponse>.Fail($"Book with id {id} not found"));

            return Ok(ApiResponse<BookResponse>.Ok(MapToResponse(book)));
        }

        // POST api/books
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<BookResponse>), 201)]
        [ProducesResponseType(typeof(ApiResponse<BookResponse>), 400)]
        public IActionResult Create([FromBody] CreateBookRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<BookResponse>.Fail(errors));
            }

            var book = new Book
            {
                Id = _nextId++,
                Title = request.Title,
                Author = request.Author,
                Description = request.Description
            };

            _books.Add(book);

            return CreatedAtAction(
                nameof(GetById),
                new { id = book.Id },
                ApiResponse<BookResponse>.Ok(MapToResponse(book), "Book created successfully")
            );
        }

        // PUT api/books/1
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<BookResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<BookResponse>), 404)]
        public IActionResult Update(int id, [FromBody] CreateBookRequest request)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);

            if (book is null)
                return NotFound(ApiResponse<BookResponse>.Fail($"Book with id {id} not found"));

            book.Title = request.Title;
            book.Author = request.Author;
            book.Description = request.Description;

            return Ok(ApiResponse<BookResponse>.Ok(MapToResponse(book), "Book updated successfully"));
        }

        // DELETE api/books/1
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiResponse<bool>), 404)]
        public IActionResult Delete(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);

            if (book is null)
                return NotFound(ApiResponse<bool>.Fail($"Book with id {id} not found"));

            _books.Remove(book);
            return Ok(ApiResponse<bool>.Ok(true, "Book deleted successfully"));
        }

        // Маппинг из Entity в Response
        private static BookResponse MapToResponse(Book book) => new()
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Description = book.Description,
            CreatedAt = book.CreatedAt
        };
    }
}
