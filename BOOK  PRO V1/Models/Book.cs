using System.ComponentModel.DataAnnotations;

namespace BOOK__PRO_V1.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; } // Primary key for the book
        [Required]
        [MaxLength(30)]
        public string Title { get; set; } // Title of the book
        [Required]
        public string Author { get; set; } // Author of the book
        [Required]
        public string Genre { get; set; } // Genre of the book
        [Required]
        public string Description { get; set; } // Description of the book
        [Required]
        public DateTime PublishedDate { get; set; } // Date when the book was published
        [Required]
        public string ISBN { get; set; } // ISBN number of the book
        [Required]
        public decimal Price { get; set; } // Price of the book
    }
}
