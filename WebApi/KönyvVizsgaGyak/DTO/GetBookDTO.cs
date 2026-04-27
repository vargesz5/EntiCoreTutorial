using System.ComponentModel.DataAnnotations;

namespace KönyvVizsgaGyak.DTO
{
    public class GetBookDTO
    {
        [MaxLength(200)]
        public required string Title { get; set; }
        [MaxLength(20)]
        public string ISBN { get; set; }

        public int PublishedYear { get; set; }

        public string AuthorName { get; set; }
    }
}
