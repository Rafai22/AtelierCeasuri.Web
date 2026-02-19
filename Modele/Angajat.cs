using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AtelierCeasuri.Web.Modele
{
    public class Angajat
    {
        public int Id { get; set; }

        [Required]
        public string Nume { get; set; } = "";

        [Required]
        public string Rol { get; set; } = "";

        [Required]
        public string Telefon { get; set; } = "";

        public ICollection<Reparatie> Reparatii { get; set; } = new List<Reparatie>();
    }
}
