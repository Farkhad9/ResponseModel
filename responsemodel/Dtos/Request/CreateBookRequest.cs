using System.ComponentModel.DataAnnotations;

namespace responsemodel.Dtos.Request
{
    public class CreateBookRequest
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200, ErrorMessage = "Title max 200 chars")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        [MaxLength(100, ErrorMessage = "Author max 100 chars")]
        public string Author { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Description max 1000 chars")]
        public string Description { get; set; } = string.Empty;
    }
}
