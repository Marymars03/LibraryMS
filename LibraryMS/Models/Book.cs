using System.ComponentModel.DataAnnotations;

namespace LibraryMS.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Author { get; set; } = "";

        public string? ISBN { get; set; }

        public int Quantity { get; set; } = 1;

        public int Available { get; set; } = 1;

        public string? CoverUrl { get; set; }
    }
}