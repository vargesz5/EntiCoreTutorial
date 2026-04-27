using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tour.Models
{
    [Table("csapat")]
    internal class Csapat
    {
        public int Id { get; set; }
        public string CsapatNev { get; set; }

        public List<Versenyzo> Versenyzok { get; set; } = new List<Versenyzo>();
    }
}
