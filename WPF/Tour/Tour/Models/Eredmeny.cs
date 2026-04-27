using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tour.Models
{
    [Table("eredmeny")]
    internal class Eredmeny
    {
        public int Id { get; set; }
        public int VersenyzoId { get; set; }
        public int Szakasz { get; set; }
        public DateTime Ido { get; set; }

        public Versenyzo Versenyzok { get; set; }
    }
}
