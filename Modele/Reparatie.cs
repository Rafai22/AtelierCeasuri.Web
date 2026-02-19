using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtelierCeasuri.Web.Modele
{
    public class Reparatie
    {
        public int Id { get; set; }

        public DateTime DataPrimire { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Nou";

        public string? DescriereProblema { get; set; }

        [ForeignKey("Ceas")]
        public int CeasId { get; set; }

        public Ceas? Ceas { get; set; }

        [ForeignKey("Angajat")]
        public int AngajatId { get; set; }

        public Angajat? Angajat { get; set; }

        public ICollection<Operatie>? Operatii { get; set; }
    }
}
