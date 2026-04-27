using System.ComponentModel.DataAnnotations;

namespace KönyvVizsgaGyak.Models
{
    public class Authors
    {
        public int Id {  get; set; }
        [MaxLength(100)]
        public required string Name { get; set; }
        public int BirthYear { get; set; }

        [MaxLength(60)]
        public string Nationality { get; set; }
        public List<Books> Books { get; set; } = new List<Books>();

    }
}
