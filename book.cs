using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookLibraryApp.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(20)]
        public string ISBN { get; set; }

        [Required]
        public int Year { get; set; }

        public int Pages { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public int AuthorId { get; set; }

        [ForeignKey("AuthorId")]
        public virtual Author Author { get; set; }

        public string GetShortInfo()
        {
            return $"{Title} ({Year})";
        }

        public string GetFullInfo()
        {
            return $"{Title}\nАвтор: {Author?.GetFullName()}\nГод: {Year}\nISBN: {ISBN}\nСтраниц: {Pages}";
        }
    }
}