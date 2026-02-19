using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtelierCeasuri.Web.Modele
{
    public class Ceas
    {
        public int Id { get; set; }

        [Required]
        public string Brand { get; set; } = "";

        [Required]
        public string Model { get; set; } = "";


        public string? Serie { get; set; }

        [ForeignKey("Client")]
        public int ClientId { get; set; }

        public Client? Client { get; set; }

        public ICollection<Reparatie>? Reparatii { get; set; }
    }
}
