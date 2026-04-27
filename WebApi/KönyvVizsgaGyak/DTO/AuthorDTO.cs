using System.ComponentModel.DataAnnotations;

namespace KönyvVizsgaGyak.DTO
{
    public class AuthorDTO
    {
        public required string Name { get; set; }
        public int BirthYear { get; set; }

        [MaxLength(60)]
        public string Nationality { get; set; }
    }
}
