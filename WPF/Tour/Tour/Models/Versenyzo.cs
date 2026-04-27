using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tour.Models
{
    [Table("versenyzo")]
    internal class Versenyzo
    {
        public int Id { get; set; }
        public string Nev { get; set; }
        public int CsapatId { get; set; }

        public string Nemzetiseg { get; set; }

        public Csapat Csapat { get; set; }
        public List<Eredmeny> Eredmenyek { get; set; } = new List<Eredmeny>();

    }
}
