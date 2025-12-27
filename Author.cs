using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BookLibraryApp.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        [StringLength(200)]
        public string Biography { get; set; }

        public virtual ICollection<Book> Books { get; set; }

        public Author()
        {
            Books = new HashSet<Book>();
        }

        public string GetFullName()
        {
            return $"{LastName} {FirstName}";
        }

        public string GetShortInfo()
        {
            return $"{LastName} {FirstName.First()}.";
        }
    }
}