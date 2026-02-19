using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtelierCeasuri.Web.Modele
{
    public class Operatie
    {
        public int Id { get; set; }

        [Required]
        public string Denumire { get; set; } = "";


        [Range(0.01, 1000000)]
        public decimal Pret { get; set; }

        [ForeignKey("Reparatie")]
        public int ReparatieId { get; set; }

        public Reparatie? Reparatie { get; set; }
    }
}
