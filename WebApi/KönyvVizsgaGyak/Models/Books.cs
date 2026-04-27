using System.ComponentModel.DataAnnotations;

namespace KönyvVizsgaGyak.Models
{
    public class Books
    {
        public int Id { get; set; }
        [MaxLength(200)]
        public required string Title { get; set; }
        [MaxLength(20)]
        public string ISBN { get; set; }

        public int PublishedYear { get; set; }

        public required int AuthorId { get; set; }
        public Authors? Authors { get; set; }

    }
}
