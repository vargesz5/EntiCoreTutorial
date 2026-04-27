using System.ComponentModel.DataAnnotations;

namespace KönyvVizsgaGyak.DTO
{
    public class BookDTO
    {
        [MaxLength(200)]
        public required string Title { get; set; }
        [MaxLength(20)]
        public string ISBN { get; set; }

        public int PublishedYear { get; set; }

        public required int AuthorId { get; set; }
    }
}
